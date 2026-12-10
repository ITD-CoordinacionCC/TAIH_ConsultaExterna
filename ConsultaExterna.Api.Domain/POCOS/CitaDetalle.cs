namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Cita con la fecha y el horario de su espacio, su médico y su consultorio.</summary>
public sealed class CitaDetalle
{
    public Guid Clave { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public Guid ClaveMedico { get; init; }

    public string NombreMedico { get; init; } = string.Empty;

    public string Especialidad { get; init; } = string.Empty;

    public Guid ClaveConsultorio { get; init; }

    public string NombreConsultorio { get; init; } = string.Empty;
}
