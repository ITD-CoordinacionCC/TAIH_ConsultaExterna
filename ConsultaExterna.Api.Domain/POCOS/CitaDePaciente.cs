using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Cita de un paciente con su fecha, su hora, la especialidad del médico, su estado y su llegada.</summary>
public sealed class CitaDePaciente
{
    public Guid Clave { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public string Especialidad { get; init; } = string.Empty;

    public EstadoCita Estado { get; init; }

    /// <summary>Hora de llegada en UTC; nula si el paciente no llegó.</summary>
    public DateTime? LlegadaEn { get; init; }
}
