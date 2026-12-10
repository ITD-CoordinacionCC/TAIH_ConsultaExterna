namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/citas/{clave}/cancelacion</c>.</summary>
public sealed class CancelarCitaModel
{
    public string Motivo { get; init; } = string.Empty;
}
