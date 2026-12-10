using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.EmitirReceta;

/// <summary>
/// La consulta se bloquea mientras se revisa, se envía la receta a Farmacia y se guarda, para que dos
/// emisiones simultáneas no dejen dos recetas. Primero se envía y después se guarda: si Farmacia la
/// rechaza o no responde, la transacción se deshace sin haber escrito nada. La receta y sus partidas
/// se guardan en la misma transacción. Si el guardado falla después del envío, el reintento manda el
/// mismo folio y Farmacia no la duplica. No notifica por el socket.
/// </summary>
public sealed class EmitirRecetaHandler(DatosReceta datos, IRelojHospital reloj)
    : IRequestHandler<EmitirRecetaCommand, Resultado<RecetaResponse>>
{
    public async Task<Resultado<RecetaResponse>> Handle(EmitirRecetaCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var consulta = await datos.Consultas.BloquearParaRegistroAsync(transaccion, comando.ClaveConsulta, cancellationToken);
        var rechazo = ReglasConsultaAbierta.Rechazar(consulta, comando.ClaveUsuarioMedico);
        if (rechazo is not null)
        {
            return Resultado<RecetaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var paraReceta = await datos.Recetas.LeerConsultaAsync(transaccion, consulta!.Id, cancellationToken);
        if (paraReceta.TieneReceta)
        {
            return Resultado<RecetaResponse>.Fallo(TipoFalla.Duplicado, [MensajesError.RecetaDuplicada]);
        }

        var folio = FoliosNota.Receta(paraReceta.FolioNota);
        var emitidaEn = reloj.AhoraUtc();
        var envio = await datos.Farmacia.RegistrarRecetaAsync(
            new RecetaFarmacia(folio, paraReceta, reloj.ALocal(emitidaEn), comando.Partidas), cancellationToken);
        if (!envio.EsExito)
        {
            return Resultado<RecetaResponse>.Fallo(envio.Falla!.Value, envio.Errores);
        }

        var registrada = envio.Valor!;
        var receta = await datos.Recetas.InsertarAsync(
            transaccion,
            new Receta
            {
                ConsultaId = consulta.Id,
                Folio = folio,
                FolioFarmacia = registrada.FolioFarmacia,
                Estado = registrada.Estado.ToString(),
                EmitidaEn = emitidaEn,
            },
            cancellationToken);
        foreach (var partida in comando.Partidas)
        {
            await datos.Partidas.InsertarAsync(transaccion, APartida(receta.Id, partida), cancellationToken);
        }

        await transaccion.CommitAsync(cancellationToken);
        return Resultado<RecetaResponse>.Exito(
            new RecetaResponse(receta.Clave, consulta.Clave, folio, registrada.FolioFarmacia, registrada.Estado));
    }

    private static PartidaReceta APartida(long recetaId, NuevaPartida partida) => new()
    {
        RecetaId = recetaId,
        ClaveMedicamento = partida.ClaveMedicamento,
        Dosis = partida.Dosis,
        ViaAdministracion = partida.ViaAdministracion.ToString(),
        FrecuenciaHoras = (short)partida.FrecuenciaHoras,
        DuracionDias = (short)partida.DuracionDias,
        Cantidad = (short)partida.Cantidad,
    };
}
