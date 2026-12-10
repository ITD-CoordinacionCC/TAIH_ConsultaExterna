using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.RegistrarLlegada;

/// <summary>Reglas del CU-07 sobre la cita a la que llega el paciente.</summary>
public static class ReglasLlegada
{
    /// <summary>Por qué no se puede registrar la llegada, o <c>null</c> si la cita existe, sigue agendada y es de hoy.</summary>
    public static Rechazo? Rechazar(CitaConFecha? cita, DateOnly hoy) =>
        cita is null ? new Rechazo(TipoFalla.NoEncontrado, MensajesError.CitaNoEncontrada)
        : cita.Estado != nameof(EstadoCita.Agendada) ? new Rechazo(TipoFalla.Validacion, MensajesError.CitaNoAgendada)
        : cita.Fecha != hoy ? new Rechazo(TipoFalla.Validacion, MensajesError.CitaNoEsDeHoy)
        : null;
}
