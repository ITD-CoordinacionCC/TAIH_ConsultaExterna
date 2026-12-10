namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Cita bloqueada para iniciar su consulta: su estado, el usuario de su médico y si ya tiene consulta.</summary>
public sealed class CitaParaConsulta
{
    public long Id { get; init; }

    public Guid Clave { get; init; }

    public string Estado { get; init; } = string.Empty;

    /// <summary>Clave del usuario del médico dueño del espacio de la cita.</summary>
    public Guid ClaveUsuarioMedico { get; init; }

    public bool TieneConsulta { get; init; }
}
