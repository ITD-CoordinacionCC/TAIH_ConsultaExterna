using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.ReferirPaciente;

/// <summary>
/// La consulta se bloquea mientras se revisa, se envía la referencia al servicio destino y se guarda,
/// para que no se cierre a la mitad. La clave y el folio se generan antes del envío y viajan al
/// destino, para que un reintento con los mismos no la duplique. Primero se envía y después se guarda:
/// si el destino la rechaza o no responde, la transacción se deshace sin haber escrito nada (el número
/// del folio que se tomó de la secuencia queda sin usar). Una consulta puede tener varias referencias.
/// </summary>
public sealed class ReferirPacienteHandler(DatosReferencia datos, IRelojHospital reloj)
    : IRequestHandler<ReferirPacienteCommand, Resultado<ReferenciaResponse>>
{
    public async Task<Resultado<ReferenciaResponse>> Handle(ReferirPacienteCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var consulta = await datos.Consultas.BloquearParaRegistroAsync(transaccion, comando.ClaveConsulta, cancellationToken);
        var rechazo = ReglasConsultaAbierta.Rechazar(consulta, comando.ClaveUsuarioMedico);
        if (rechazo is not null)
        {
            return Resultado<ReferenciaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var nueva = comando.Referencia;
        var diagnostico = await datos.Referencias.LeerDiagnosticoAsync(transaccion, consulta!.Id, nueva.CodigoCie10, cancellationToken);
        if (diagnostico is null)
        {
            return Resultado<ReferenciaResponse>.Fallo(TipoFalla.Validacion, [MensajesError.DiagnosticoAjeno]);
        }

        var referidaEn = reloj.AhoraUtc();
        var numero = await datos.Referencias.SiguienteNumeroAsync(transaccion, cancellationToken);
        var enviada = new ReferenciaEnviada(
            Guid.CreateVersion7(referidaEn),
            FoliosNota.Referencia(reloj.ALocal(referidaEn).Year, numero),
            await datos.Referencias.LeerConsultaAsync(transaccion, consulta.Id, cancellationToken),
            nueva,
            diagnostico,
            referidaEn);
        var envio = await datos.Destinos.First(destino => destino.Servicio == nueva.ServicioDestino).ReferirAsync(enviada, cancellationToken);
        if (!envio.EsExito)
        {
            return Resultado<ReferenciaResponse>.Fallo(envio.Falla!.Value, envio.Errores);
        }

        await datos.Referencias.InsertarAsync(
            transaccion,
            new Referencia
            {
                Clave = enviada.Clave,
                ConsultaId = consulta.Id,
                DiagnosticoId = diagnostico.Id,
                ServicioDestino = nueva.ServicioDestino.ToString(),
                Motivo = nueva.Motivo,
                Prioridad = nueva.Prioridad.ToString(),
                Folio = enviada.Folio,
                FolioDestino = envio.Valor!,
                ReferidaEn = referidaEn,
            },
            cancellationToken);

        await transaccion.CommitAsync(cancellationToken);
        return Resultado<ReferenciaResponse>.Exito(
            new ReferenciaResponse(enviada.Clave, consulta.Clave, enviada.Folio, nueva.ServicioDestino, envio.Valor!));
    }
}
