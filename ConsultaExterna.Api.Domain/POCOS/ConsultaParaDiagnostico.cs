namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Consulta bloqueada para registrar un diagnóstico: su estado y el usuario de su médico.</summary>
public sealed class ConsultaParaDiagnostico
{
    public long Id { get; init; }

    public Guid Clave { get; init; }

    public string Estado { get; init; } = string.Empty;

    /// <summary>Clave del usuario del médico que atiende la consulta.</summary>
    public Guid ClaveUsuarioMedico { get; init; }
}
