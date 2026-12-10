using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.CerrarConsulta;

/// <summary>Reglas del CU-19 sobre la consulta abierta que se cierra.</summary>
public static class ReglasCierre
{
    /// <summary>Por qué no se puede cerrar, o <c>null</c> si tiene diagnóstico principal y la fecha de seguimiento, si hay, es posterior a hoy.</summary>
    public static Rechazo? Rechazar(NotaConsulta nota, NuevoCierre cierre, DateOnly hoy) =>
        !nota.TienePrincipal ? new Rechazo(TipoFalla.Validacion, MensajesError.SinDiagnosticoPrincipal)
        : cierre.FechaSeguimiento <= hoy ? new Rechazo(TipoFalla.Validacion, MensajesError.SeguimientoNoFuturo)
        : null;
}
