namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/consultas</c>: la cita y la valoración inicial.</summary>
public sealed class IniciarConsultaModel
{
    public Guid ClaveCita { get; init; }

    /// <summary><c>PRIMERA_VEZ</c> o <c>SUBSECUENTE</c>.</summary>
    public string TipoConsulta { get; init; } = string.Empty;

    public string MotivoConsulta { get; init; } = string.Empty;

    public string PadecimientoActual { get; init; } = string.Empty;

    public required SignosVitalesModel SignosVitales { get; init; }

    public string ExploracionFisica { get; init; } = string.Empty;
}
