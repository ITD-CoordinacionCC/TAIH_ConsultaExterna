namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Espacio con su fecha, su médico y su consultorio, para agendar una cita en él.</summary>
public sealed class EspacioDetalle
{
    public long Id { get; init; }

    public Guid Clave { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public bool Ocupado { get; init; }

    public Guid ClaveMedico { get; init; }

    public string NombreMedico { get; init; } = string.Empty;

    public string Especialidad { get; init; } = string.Empty;

    public Guid ClaveConsultorio { get; init; }

    public string NombreConsultorio { get; init; } = string.Empty;
}
