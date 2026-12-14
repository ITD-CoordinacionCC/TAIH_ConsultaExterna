using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.RecibirSolicitudCita;

/// <summary>Reglas de REC-003 sobre la solicitud que llega.</summary>
public static class ReglasSolicitudRecibida
{
    /// <summary>Por qué no se recibe la solicitud, o <c>null</c> si se puede guardar.</summary>
    public static Rechazo? Rechazar(NuevaSolicitudCita solicitud, DateOnly hoy, long? especialidadId, bool duplicada) =>
        especialidadId is null ? new Rechazo(TipoFalla.Validacion, MensajesError.EspecialidadNoEnCatalogo)
        : solicitud.FechaSugerida < hoy ? new Rechazo(TipoFalla.Validacion, MensajesError.FechaSugeridaPasada)
        : duplicada ? new Rechazo(TipoFalla.Duplicado, MensajesError.SolicitudCitaDuplicada)
        : null;
}
