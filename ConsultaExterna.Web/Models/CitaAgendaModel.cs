namespace ConsultaExterna.Web.Models;

/// <summary>Cita de la agenda del médico; <c>LlegadaEn</c> en UTC, nula si el paciente no ha llegado.</summary>
public sealed class CitaAgendaModel
{
    public Guid Clave { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public string NombrePaciente { get; init; } = string.Empty;

    /// <summary>Clave del paciente en Trabajo Social, para abrir su historial (CU-13).</summary>
    public Guid ClavePaciente { get; init; }

    public required ConsultorioModel Consultorio { get; init; }

    /// <summary>Estado como lo manda la API: <c>AGENDADA</c>, <c>EN_ESPERA</c>, <c>EN_CONSULTA</c> o <c>ATENDIDA</c>.</summary>
    public string Estado { get; init; } = string.Empty;

    public DateTime? LlegadaEn { get; init; }

    /// <summary>Clave de la consulta de la cita; nula si no se ha iniciado.</summary>
    public Guid? ClaveConsulta { get; init; }

    /// <summary>Tipo de la consulta como lo manda la API (<c>PRIMERA_VEZ</c> o <c>SUBSECUENTE</c>); nulo si no se ha iniciado.</summary>
    public string? TipoConsulta { get; init; }
}
