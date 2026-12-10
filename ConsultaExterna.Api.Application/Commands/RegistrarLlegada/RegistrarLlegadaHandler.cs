using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RegistrarLlegada;

/// <summary>
/// La cita se bloquea mientras se revisa y se actualiza, para que dos registros simultáneos no la
/// pasen a espera dos veces. No cambia la disponibilidad de ningún espacio, así que no notifica.
/// </summary>
public sealed class RegistrarLlegadaHandler(
    IConexionesBaseDatos conexiones,
    ICitasRepository citas,
    IRelojHospital reloj) : IRequestHandler<RegistrarLlegadaCommand, Resultado<LlegadaCitaResponse>>
{
    public async Task<Resultado<LlegadaCitaResponse>> Handle(RegistrarLlegadaCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var cita = await citas.BloquearConFechaAsync(transaccion, comando.ClaveCita, cancellationToken);
        var rechazo = ReglasLlegada.Rechazar(cita, DateOnly.FromDateTime(reloj.AhoraLocal()));
        if (rechazo is not null)
        {
            return Resultado<LlegadaCitaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var llegadaEn = reloj.AhoraUtc();
        await citas.RegistrarLlegadaAsync(transaccion, cita!.Id, llegadaEn, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return Resultado<LlegadaCitaResponse>.Exito(new LlegadaCitaResponse(cita.Clave, EstadoCita.EnEspera, llegadaEn.UtcDateTime));
    }
}
