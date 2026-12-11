namespace ConsultaExterna.Web.Models;

/// <summary>
/// Un estudio de la hoja de indicaciones o del historial, como lo regresa la API. El tipo es <c>RADIOGRAFIA</c>,
/// <c>ULTRASONIDO</c>, <c>TOMOGRAFIA</c> o <c>RESONANCIA</c>, y la prioridad, <c>ORDINARIA</c> o <c>PREFERENTE</c>.
/// </summary>
public sealed class EstudioSolicitadoModel
{
    /// <summary>Clave para consultar su resultado (CU-15).</summary>
    public Guid Clave { get; init; }

    public string TipoEstudio { get; init; } = string.Empty;

    public string RegionAnatomica { get; init; } = string.Empty;

    public string Prioridad { get; init; } = string.Empty;

    public string FolioImagenologia { get; init; } = string.Empty;
}
