using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.AgendarCita;

/// <summary>Reglas del CU-04 cuando la cita atiende una solicitud de otro módulo (REC-003).</summary>
public static class ReglasSolicitudCita
{
    /// <summary>
    /// Por qué la cita no puede atender la solicitud, o <c>null</c> si existe, no tiene otra cita y es
    /// del mismo paciente y de la especialidad del espacio.
    /// </summary>
    public static Rechazo? Rechazar(SolicitudParaCita? solicitud, Guid clavePaciente, string especialidad) =>
        solicitud is null ? new Rechazo(TipoFalla.NoEncontrado, MensajesError.SolicitudCitaNoEncontrada)
        : solicitud.Programada ? new Rechazo(TipoFalla.Duplicado, MensajesError.SolicitudCitaProgramada)
        : solicitud.ClavePaciente != clavePaciente || solicitud.Especialidad != especialidad
            ? new Rechazo(TipoFalla.Validacion, MensajesError.SolicitudCitaNoCorresponde)
        : null;
}
