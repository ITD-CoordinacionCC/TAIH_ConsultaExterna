namespace ConsultaExterna.Web.Models;

/// <summary>
/// Una receta como la regresa la API: la emitida (CU-17) y la de una consulta en el historial y en la
/// hoja de indicaciones. El estado es <c>LISTA_PARA_RECOGER</c> o <c>PARCIAL_CON_VALE</c>.
/// </summary>
public sealed class RecetaModel
{
    public string Folio { get; init; } = string.Empty;

    public string FolioFarmacia { get; init; } = string.Empty;

    public string Estado { get; init; } = string.Empty;
}
