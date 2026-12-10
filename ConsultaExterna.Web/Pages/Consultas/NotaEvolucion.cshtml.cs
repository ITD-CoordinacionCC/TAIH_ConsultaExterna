using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-11 · Registrar nota de evolución. Se abre desde una cita en consulta subsecuente de la agenda;
/// muestra al paciente si la consulta está en la agenda de hoy del médico, y al guardar regresa a la
/// agenda. La API decide si la nota se puede registrar.
/// </summary>
public sealed class NotaEvolucionModel(IConsultasService consultas, IAgendaService agenda, RelojHospital reloj) : PageModel
{
    public const string NotaRegistrada = "Nota de evolución registrada";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveConsulta { get; set; }

    [BindProperty]
    public EntradaNotaEvolucion Entrada { get; set; } = new();

    public List<SelectListItem> Respuestas { get; } = OpcionesLista.Desde(EntradaNotaEvolucion.Respuestas);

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
            var resultado = await consultas.RegistrarNotaEvolucionAsync(ClaveConsulta, Entrada.ANota(), cancellationToken);
            if (resultado.EsExito)
            {
                Confirmacion = NotaRegistrada;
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

/// <summary>Nota de evolución que captura el médico; la API revisa las reglas de la consulta.</summary>
public sealed class EntradaNotaEvolucion
{
    public const string Mejoria = "MEJORIA";
    public const string SinCambios = "SIN_CAMBIOS";
    public const string Empeoramiento = "EMPEORAMIENTO";
    public const int LongitudTexto = 2000;

    /// <summary>Opciones de la respuesta al tratamiento: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Respuestas = new()
    {
        [Mejoria] = "Mejoría",
        [SinCambios] = "Sin cambios",
        [Empeoramiento] = "Empeoramiento",
    };

    [Display(Name = "Evolución")]
    [Required(ErrorMessage = "Captura la evolución del paciente.")]
    [MaxLength(LongitudTexto, ErrorMessage = "La evolución admite hasta {1} caracteres.")]
    public string? Evolucion { get; set; }

    [Display(Name = "Respuesta al tratamiento")]
    [Required(ErrorMessage = "Elige la respuesta al tratamiento.")]
    public string? RespuestaTratamiento { get; set; }

    [Display(Name = "Ajuste del tratamiento")]
    [Required(ErrorMessage = "Captura el ajuste del tratamiento.")]
    [MaxLength(LongitudTexto, ErrorMessage = "El ajuste admite hasta {1} caracteres.")]
    public string? AjusteTratamiento { get; set; }

    /// <summary>El cuerpo para la API; solo se llama con la entrada válida.</summary>
    public RegistrarNotaEvolucionModel ANota() => new()
    {
        Evolucion = Evolucion!,
        RespuestaTratamiento = RespuestaTratamiento!,
        AjusteTratamiento = AjusteTratamiento!,
    };
}
