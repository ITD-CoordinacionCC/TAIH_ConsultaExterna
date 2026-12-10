using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.ReprogramarCita;

public sealed class ReprogramarCitaHandler(
    DatosCita datos,
    INotificadorDisponibilidad notificador,
    IRelojHospital reloj) : IRequestHandler<ReprogramarCitaCommand, Resultado<CitaResponse>>
{
    public async Task<Resultado<CitaResponse>> Handle(ReprogramarCitaCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var cita = await datos.Citas.BloquearPorClaveAsync(transaccion, comando.ClaveCita, cancellationToken);
        var rechazoCita = ReglasCita.Rechazar(cita);
        if (rechazoCita is not null)
        {
            return Resultado<CitaResponse>.Fallo(rechazoCita.Falla, [rechazoCita.Mensaje]);
        }

        // El espacio actual y el nuevo se bloquean juntos. Si el nuevo es el mismo, ya está ocupado (409).
        var espacios = await datos.Espacios.BloquearDetallesAsync(
            transaccion, cita!.EspacioId, comando.ClaveEspacio, cancellationToken);
        var anterior = espacios.Single(espacio => espacio.Id == cita.EspacioId);
        var nuevo = espacios.Find(espacio => espacio.Clave == comando.ClaveEspacio);
        var rechazoEspacio = ReglasCita.Rechazar(nuevo, reloj.AhoraLocal());
        if (rechazoEspacio is not null)
        {
            return Resultado<CitaResponse>.Fallo(rechazoEspacio.Falla, [rechazoEspacio.Mensaje]);
        }

        await datos.Citas.CambiarEspacioAsync(transaccion, cita.Id, nuevo!.Id, cancellationToken);
        await datos.Espacios.MarcarOcupadoAsync(transaccion, anterior.Id, false, cancellationToken);
        await datos.Espacios.MarcarOcupadoAsync(transaccion, nuevo.Id, true, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        await notificador.NotificarAsync(
            [MapeoCitas.Disponibilidad(anterior, libre: true), MapeoCitas.Disponibilidad(nuevo, libre: false)],
            cancellationToken);

        return Resultado<CitaResponse>.Exito(MapeoCitas.Cita(cita.Clave, nuevo));
    }
}
