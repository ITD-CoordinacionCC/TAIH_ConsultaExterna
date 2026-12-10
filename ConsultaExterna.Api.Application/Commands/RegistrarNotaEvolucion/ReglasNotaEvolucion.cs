using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.RegistrarNotaEvolucion;

/// <summary>Reglas del CU-11 sobre la consulta de la nota de evolución.</summary>
public static class ReglasNotaEvolucion
{
    /// <summary>
    /// Por qué no se puede registrar la nota, o <c>null</c> si la consulta existe, es del médico, está
    /// abierta y es subsecuente.
    /// </summary>
    public static Rechazo? RechazarConsulta(ConsultaParaRegistro? consulta, Guid claveUsuarioMedico) =>
        ReglasConsultaAbierta.Rechazar(consulta, claveUsuarioMedico)
        ?? (consulta!.Tipo != nameof(TipoConsulta.Subsecuente)
            ? new Rechazo(TipoFalla.Validacion, MensajesError.ConsultaNoSubsecuente)
            : null);
}
