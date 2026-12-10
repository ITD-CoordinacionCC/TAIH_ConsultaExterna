namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/consultas/{clave}/diagnosticos</c>.</summary>
public sealed class RegistrarDiagnosticoModel
{
    public string CodigoCie10 { get; init; } = string.Empty;

    /// <summary><c>PRINCIPAL</c> o <c>SECUNDARIO</c>.</summary>
    public string Tipo { get; init; } = string.Empty;

    /// <summary><c>PRESUNTIVO</c> o <c>DEFINITIVO</c>.</summary>
    public string Certeza { get; init; } = string.Empty;

    public string? Observaciones { get; init; }
}
