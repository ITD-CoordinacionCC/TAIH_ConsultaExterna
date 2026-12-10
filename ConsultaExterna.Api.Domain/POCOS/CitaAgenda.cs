using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Cita de la agenda del médico: su horario, su paciente, su consultorio, su estado y su llegada.</summary>
public sealed class CitaAgenda
{
    public Guid Clave { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public string NombrePaciente { get; init; } = string.Empty;

    /// <summary>Clave del paciente en Trabajo Social, para abrir su historial (CU-13).</summary>
    public Guid ClavePaciente { get; init; }

    public Guid ClaveConsultorio { get; init; }

    public string NombreConsultorio { get; init; } = string.Empty;

    public EstadoCita Estado { get; init; }

    /// <summary>Hora de llegada en UTC; nula si el paciente no ha llegado.</summary>
    public DateTime? LlegadaEn { get; init; }

    /// <summary>Clave de la consulta de la cita; nula si no se ha iniciado.</summary>
    public Guid? ClaveConsulta { get; init; }

    /// <summary>Tipo de la consulta de la cita; nulo si no se ha iniciado.</summary>
    public TipoConsulta? TipoConsulta { get; init; }
}
