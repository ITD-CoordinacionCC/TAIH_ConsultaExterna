namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Lo que el CU-04 revisa de la solicitud que atiende la cita.</summary>
public sealed class SolicitudParaCita
{
    public Guid ClavePaciente { get; init; }

    public string Especialidad { get; init; } = string.Empty;

    /// <summary>Si ya tiene una cita que no se canceló.</summary>
    public bool Programada { get; init; }
}
