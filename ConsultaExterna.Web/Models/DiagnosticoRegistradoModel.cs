namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta de <c>POST api/interna/consultas/{clave}/diagnosticos</c>: el diagnóstico registrado.</summary>
public sealed class DiagnosticoRegistradoModel
{
    public string CodigoCie10 { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;
}
