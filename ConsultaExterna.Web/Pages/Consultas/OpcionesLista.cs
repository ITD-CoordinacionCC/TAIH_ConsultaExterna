using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>Opciones de una lista desplegable a partir de un catálogo fijo: el valor de la API y su texto.</summary>
public static class OpcionesLista
{
    public static List<SelectListItem> Desde(Dictionary<string, string> catalogo) =>
        [.. catalogo.Select(opcion => new SelectListItem(opcion.Value, opcion.Key))];
}
