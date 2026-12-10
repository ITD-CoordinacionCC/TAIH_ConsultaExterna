using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.CancelarCita;

/// <summary>
/// La cita y su espacio se bloquean, la cita pasa a cancelada y el espacio queda libre en una sola
/// transacción; después de confirmarla se avisa por el socket que el espacio está libre.
/// </summary>
public sealed class CancelarCitaHandler(
    DatosCita datos,
    INotificadorDisponibilidad notificador,
    IRelojHospital reloj) : IRequestHandler<CancelarCitaCommand, Resultado<CitaCanceladaResponse>>
{
    public async Task<Resultado<CitaCanceladaResponse>> Handle(CancelarCitaCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var cita = await datos.Citas.BloquearPorClaveAsync(transaccion, comando.ClaveCita, cancellationToken);
        var rechazo = ReglasCita.Rechazar(cita);
        if (rechazo is not null)
        {
            return Resultado<CitaCanceladaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var espacio = await datos.Espacios.BloquearDetallePorIdAsync(transaccion, cita!.EspacioId, cancellationToken);
        var canceladaEn = reloj.AhoraUtc();
        await datos.Citas.CancelarAsync(transaccion, cita.Id, comando.Motivo, canceladaEn, cancellationToken);
        await datos.Espacios.MarcarOcupadoAsync(transaccion, espacio.Id, false, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        await notificador.NotificarAsync([MapeoCitas.Disponibilidad(espacio, libre: true)], cancellationToken);

        return Resultado<CitaCanceladaResponse>.Exito(
            new CitaCanceladaResponse(cita.Clave, EstadoCita.Cancelada, comando.Motivo, canceladaEn.UtcDateTime));
    }
}
