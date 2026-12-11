namespace ConsultaExterna.Web.Models;

/// <summary>
/// Respuesta de <c>GET api/interna/estudios/{clave}</c> (CU-15): el estudio, su estado en Imagenología
/// (<c>SOLICITADA</c>, <c>PROGRAMADA</c>, <c>REALIZADA</c>, <c>INTERPRETADA</c> o <c>CANCELADA</c>), sus
/// fechas con su desfase (UTC) y su informe, nulo mientras no esté interpretado.
/// </summary>
public sealed class ResultadoEstudioModel
{
    public string TipoEstudio { get; init; } = string.Empty;

    public string RegionAnatomica { get; init; } = string.Empty;

    public string Prioridad { get; init; } = string.Empty;

    public string FolioImagenologia { get; init; } = string.Empty;

    public string Estado { get; init; } = string.Empty;

    public DateTimeOffset? FechaProgramada { get; init; }

    public DateTimeOffset? FechaRealizacion { get; init; }

    public InformeEstudioModel? Informe { get; init; }
}

/// <summary>Informe del radiólogo, con la fecha de interpretación con su desfase (UTC).</summary>
public sealed class InformeEstudioModel
{
    public string Hallazgos { get; init; } = string.Empty;

    public string Conclusion { get; init; } = string.Empty;

    public string NombreRadiologo { get; init; } = string.Empty;

    public string CedulaRadiologo { get; init; } = string.Empty;

    public DateTimeOffset FechaInterpretacion { get; init; }
}
