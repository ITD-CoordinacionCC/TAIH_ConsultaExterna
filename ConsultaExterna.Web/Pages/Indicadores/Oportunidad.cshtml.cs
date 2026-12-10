using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Indicadores;

/// <summary>
/// CU-21 · Consultar indicadores de oportunidad (jefe de servicio). La API revisa el rango de fechas;
/// la página muestra una fila por especialidad.
/// </summary>
public sealed class OportunidadModel(IEspecialidadesService especialidades, IIndicadoresService indicadores) : PageModel
{
    public const string SinCitas = "No hay citas en ese rango.";
    public const string SinDato = "—";

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Desde")]
    [Required(ErrorMessage = "Captura la fecha desde.")]
    public DateOnly? Desde { get; set; }

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Hasta")]
    [Required(ErrorMessage = "Captura la fecha hasta.")]
    public DateOnly? Hasta { get; set; }

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Especialidad (opcional)")]
    public Guid? ClaveEspecialidad { get; set; }

    public List<SelectListItem> Especialidades { get; private set; } = [];

    /// <summary>Indicadores consultados; nulo mientras no se consulte.</summary>
    public List<IndicadoresEspecialidadModel>? Indicadores { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // Al abrir la página sin filtros solo se muestra el formulario, sin errores.
        var sinFiltros = Request.Query.Count == 0;
        if (sinFiltros)
        {
            ModelState.Clear();
        }

        var lista = await especialidades.ListarAsync(cancellationToken);
        lista.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Especialidades = lista.Datos!.ConvertAll(especialidad => new SelectListItem(especialidad.Nombre, especialidad.Clave.ToString()));
        if (sinFiltros || !ModelState.IsValid)
        {
            return;
        }

        var resultado = await indicadores.ConsultarAsync(Desde!.Value, Hasta!.Value, ClaveEspecialidad, cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        // Si la API rechaza el rango, solo se muestra su error, sin tabla ni aviso de que no hay citas.
        Indicadores = resultado.EsExito ? resultado.Datos : null;
    }

    /// <summary>Un promedio con un decimal, o una raya si no hay datos.</summary>
    public static string Promedio(decimal? valor) =>
        valor?.ToString("0.0", CultureInfo.InvariantCulture) ?? SinDato;
}
