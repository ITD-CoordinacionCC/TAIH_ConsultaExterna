using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>CU-02 · Consultar disponibilidad de citas (recepción).</summary>
public sealed class DisponibilidadModel(
    IEspecialidadesService especialidades,
    IMedicosService medicos,
    IEspaciosService espacios) : PageModel
{
    [BindProperty(SupportsGet = true)]
    [Display(Name = "Especialidad")]
    [Required(ErrorMessage = "Elige la especialidad.")]
    public Guid? ClaveEspecialidad { get; set; }

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Fecha")]
    [Required(ErrorMessage = "Captura la fecha.")]
    public DateOnly? Fecha { get; set; }

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Médico (opcional)")]
    public Guid? ClaveMedico { get; set; }

    public List<SelectListItem> Especialidades { get; private set; } = [];

    public List<SelectListItem> Medicos { get; private set; } = [];

    /// <summary>Espacios libres consultados; nulo mientras no se consulte.</summary>
    public List<EspacioDisponibleModel>? Espacios { get; private set; }

    /// <summary>Especialidad y fecha consultadas, para reconocer los avisos del socket que las afectan.</summary>
    public string EspecialidadConsultada =>
        Especialidades.Find(especialidad => especialidad.Value == ClaveEspecialidad.ToString())?.Text ?? string.Empty;

    public string FechaConsultada => Fecha!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // Al abrir la página sin filtros solo se muestra el formulario, sin errores.
        var sinFiltros = Request.Query.Count == 0;
        if (sinFiltros)
        {
            ModelState.Clear();
        }

        await CargarCatalogosAsync(cancellationToken);
        if (sinFiltros || !ModelState.IsValid)
        {
            return;
        }

        var resultado = await espacios.ConsultarDisponibilidadAsync(
            ClaveEspecialidad!.Value, Fecha!.Value, ClaveMedico, cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Espacios = resultado.Datos;
    }

    private async Task CargarCatalogosAsync(CancellationToken cancellationToken)
    {
        var listaEspecialidades = await especialidades.ListarAsync(cancellationToken);
        var listaMedicos = await medicos.ListarAsync(cancellationToken);
        listaEspecialidades.Errores.Concat(listaMedicos.Errores).ToList()
            .ForEach(error => ModelState.AddModelError(string.Empty, error));
        Especialidades = listaEspecialidades.Datos!.ConvertAll(especialidad =>
            new SelectListItem(especialidad.Nombre, especialidad.Clave.ToString()));
        Medicos = listaMedicos.Datos!.ConvertAll(medico =>
            new SelectListItem($"{medico.Nombre} · {medico.Especialidad}", medico.Clave.ToString()));
    }
}
