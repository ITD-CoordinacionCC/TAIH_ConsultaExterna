namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/consultas/{clave}/acciones-preventivas</c>.</summary>
public sealed class RegistrarAccionPreventivaModel
{
    /// <summary><c>ORIENTACION</c>, <c>VACUNACION</c> o <c>DETECCION</c>.</summary>
    public string Tipo { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;

    /// <summary>Solo cuenta en la detección.</summary>
    public string? Resultado { get; init; }
}
