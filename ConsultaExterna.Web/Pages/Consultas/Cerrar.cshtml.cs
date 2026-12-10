using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-19 · Cerrar consulta y enviarla al expediente. Se abre desde una cita en consulta de la agenda;
/// muestra al paciente si la consulta está en la agenda de hoy del médico, y al cerrar regresa a la
/// agenda con el folio de Expediente Clínico. La API decide si la consulta se puede cerrar.
/// </summary>
public sealed class CerrarModel(IConsultasService consultas, IAgendaService agenda, RelojHospital reloj) : PageModel
{
    /// <summary>Confirmación para la agenda; <c>{0}</c> es el folio del documento en Expediente Clínico.</summary>
    public const string ConsultaCerrada = "Consulta cerrada e integrada al expediente con el folio {0}.";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveConsulta { get; set; }

    [BindProperty]
    public EntradaCierre Entrada { get; set; } = new();

    /// <summary>La cita de la consulta en la agenda de hoy del médico; nula si no está en ella.</summary>
    public CitaAgendaModel? Cita { get; private set; }

    /// <summary>Mensaje para la agenda al volver a ella.</summary>
    [TempData]
    public string? Confirmacion { get; set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => CargarCitaAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await consultas.CerrarAsync(ClaveConsulta, Entrada.ACierre(), cancellationToken);
            if (resultado.EsExito)
            {
                Confirmacion = string.Format(CultureInfo.InvariantCulture, ConsultaCerrada, resultado.Datos!.FolioExpediente);
                return RedirectToPage(Paginas.Agenda);
            }

            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        }

        await CargarCitaAsync(cancellationToken);
        return Page();
    }

    /// <summary>Busca la consulta en la agenda de hoy para mostrar al paciente; si la agenda falla, su error se muestra y la lista llega vacía.</summary>
    private async Task CargarCitaAsync(CancellationToken cancellationToken)
    {
        var deHoy = await agenda.ConsultarAsync(reloj.Hoy(), cancellationToken);
        deHoy.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Cita = deHoy.Datos!.Find(cita => Nullable.Equals(cita.ClaveConsulta, ClaveConsulta));
    }
}

/// <summary>Cierre que captura el médico; la API revisa las reglas de la consulta y la fecha de seguimiento.</summary>
public sealed class EntradaCierre
{
    public const int LongitudPlan = 2000;

    [Display(Name = "Plan de manejo")]
    [Required(ErrorMessage = "Captura el plan de manejo.")]
    [MaxLength(LongitudPlan, ErrorMessage = "El plan de manejo admite hasta {1} caracteres.")]
    public string? PlanManejo { get; set; }

    [Display(Name = "Fecha sugerida de seguimiento")]
    public DateOnly? FechaSeguimiento { get; set; }

    /// <summary>El cuerpo para la API; solo se llama con la entrada válida.</summary>
    public CerrarConsultaModel ACierre() => new() { PlanManejo = PlanManejo!, FechaSeguimiento = FechaSeguimiento };
}
