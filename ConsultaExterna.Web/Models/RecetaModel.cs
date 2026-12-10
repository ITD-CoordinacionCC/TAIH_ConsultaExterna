namespace ConsultaExterna.Web.Models;

/// <summary>
/// La receta emitida (CU-17), como la regresa la API. El estado es <c>LISTA_PARA_RECOGER</c> o
/// <c>PARCIAL_CON_VALE</c>.
/// </summary>
public sealed class RecetaModel
{
    public string Folio { get; init; } = string.Empty;

    public string FolioFarmacia { get; init; } = string.Empty;

    public string Estado { get; init; } = string.Empty;
}
