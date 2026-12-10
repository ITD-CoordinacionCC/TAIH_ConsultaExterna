using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Cita de la agenda del médico; <c>LlegadaEn</c> va en UTC y es nula si el paciente no ha llegado.</summary>
public sealed class CitaAgendaResponse
{
    public Guid Clave { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public string NombrePaciente { get; init; } = string.Empty;

    public required ConsultorioResponse Consultorio { get; init; }

    public EstadoCita Estado { get; init; }

    public DateTime? LlegadaEn { get; init; }
}
