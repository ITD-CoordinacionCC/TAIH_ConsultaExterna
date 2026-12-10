using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>La receta de una consulta como texto, en el historial y en la hoja de indicaciones.</summary>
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

    /// <summary>"folio · Farmacia folio · estado".</summary>
    public static string De(RecetaModel receta) =>
        $"{receta.Folio} · Farmacia {receta.FolioFarmacia} · {Estado(receta.Estado)}";

    public static string Estado(string estado) => Estados.GetValueOrDefault(estado, estado);
}
