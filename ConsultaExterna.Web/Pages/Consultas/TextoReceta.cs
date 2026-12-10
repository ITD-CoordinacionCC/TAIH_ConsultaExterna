namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>Textos de la receta en la Web.</summary>
public static class TextoReceta
{
    public const string ListaParaRecoger = "LISTA_PARA_RECOGER";
    public const string ParcialConVale = "PARCIAL_CON_VALE";

    /// <summary>Texto de cada estado de la receta en Farmacia.</summary>
    private static readonly Dictionary<string, string> Estados = new()
    {
        [ListaParaRecoger] = "lista para recoger",
        [ParcialConVale] = "surtida en parte, con vale",
    };

    public static string Estado(string estado) => Estados.GetValueOrDefault(estado, estado);
}
