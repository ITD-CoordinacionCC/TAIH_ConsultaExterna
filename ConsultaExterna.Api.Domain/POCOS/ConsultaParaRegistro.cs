namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Consulta bloqueada para registrar algo en ella (diagnóstico, nota de evolución…): su estado, su
/// tipo y el usuario de su médico.
/// </summary>
public sealed class ConsultaParaRegistro
{
    public long Id { get; init; }

    public Guid Clave { get; init; }

    /// <summary>Nombre de un <see cref="Enums.EstadoConsulta"/>.</summary>
    public string Estado { get; init; } = string.Empty;

    /// <summary>Nombre de un <see cref="Enums.TipoConsulta"/>.</summary>
    public string Tipo { get; init; } = string.Empty;

    /// <summary>Clave del usuario del médico que atiende la consulta.</summary>
    public Guid ClaveUsuarioMedico { get; init; }
}
