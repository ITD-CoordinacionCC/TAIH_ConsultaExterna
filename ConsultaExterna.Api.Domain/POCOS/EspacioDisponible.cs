namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Espacio libre con su médico, especialidad y consultorio.</summary>
public sealed class EspacioDisponible
{
    public Guid Clave { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public Guid ClaveMedico { get; init; }

    public string NombreMedico { get; init; } = string.Empty;

    public string Especialidad { get; init; } = string.Empty;

    public Guid ClaveConsultorio { get; init; }

    public string NombreConsultorio { get; init; } = string.Empty;
}
