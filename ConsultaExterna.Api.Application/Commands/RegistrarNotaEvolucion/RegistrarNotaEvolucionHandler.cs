using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RegistrarNotaEvolucion;

/// <summary>
/// La consulta se bloquea mientras se revisa y se guarda la nota, para que dos registros
/// simultáneos no dejen dos notas. No notifica por el socket.
/// </summary>
public sealed class RegistrarNotaEvolucionHandler(DatosNotaEvolucion datos, IRelojHospital reloj)
    : IRequestHandler<RegistrarNotaEvolucionCommand, Resultado<NotaEvolucionResponse>>
{
    public async Task<Resultado<NotaEvolucionResponse>> Handle(RegistrarNotaEvolucionCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var consulta = await datos.Consultas.BloquearParaRegistroAsync(transaccion, comando.ClaveConsulta, cancellationToken);
        var rechazo = ReglasNotaEvolucion.RechazarConsulta(consulta, comando.ClaveUsuarioMedico);
        if (rechazo is not null)
        {
            return Resultado<NotaEvolucionResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        if (await datos.Notas.ExisteDeConsultaAsync(transaccion, consulta!.Id, cancellationToken))
        {
            return Resultado<NotaEvolucionResponse>.Fallo(TipoFalla.Duplicado, [MensajesError.NotaEvolucionDuplicada]);
        }

        var nota = comando.Nota;
        var insertada = await datos.Notas.InsertarAsync(transaccion, new NotaEvolucion
        {
            ConsultaId = consulta.Id,
            Evolucion = nota.Evolucion,
            RespuestaTratamiento = nota.RespuestaTratamiento.ToString(),
            AjusteTratamiento = nota.AjusteTratamiento,
            RegistradaEn = reloj.AhoraUtc(),
        }, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return Resultado<NotaEvolucionResponse>.Exito(new NotaEvolucionResponse(
            insertada.Clave, consulta.Clave, nota.Evolucion, nota.RespuestaTratamiento, nota.AjusteTratamiento));
    }
}
