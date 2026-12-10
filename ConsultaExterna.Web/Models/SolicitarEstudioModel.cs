namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/consultas/{clave}/estudios</c>.</summary>
public sealed class SolicitarEstudioModel
{
    /// <summary><c>RADIOGRAFIA</c>, <c>ULTRASONIDO</c>, <c>TOMOGRAFIA</c> o <c>RESONANCIA</c>.</summary>
    public string TipoEstudio { get; init; } = string.Empty;

    public string RegionAnatomica { get; init; } = string.Empty;

    public string JustificacionClinica { get; init; } = string.Empty;

    /// <summary><c>ORDINARIA</c> o <c>PREFERENTE</c>.</summary>
    public string Prioridad { get; init; } = string.Empty;
}
