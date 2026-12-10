using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Cita de la agenda del médico; <c>LlegadaEn</c> va en UTC y es nula si el paciente no ha llegado,
/// y <c>ClaveConsulta</c> es nula si su consulta no se ha iniciado.
/// </summary>
public sealed class CitaAgendaResponse
{
    public Guid Clave { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public string NombrePaciente { get; init; } = string.Empty;

    public required ConsultorioResponse Consultorio { get; init; }

    public EstadoCita Estado { get; init; }

    public DateTime? LlegadaEn { get; init; }

    /// <summary>Clave de la consulta de la cita (CU-09); nula si no se ha iniciado.</summary>
    public Guid? ClaveConsulta { get; init; }
}
