using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-12 · Registrar acción preventiva. Se abre desde una cita en consulta de la agenda; muestra al
/// paciente si la consulta está en la agenda de hoy del médico, y después de cada registro deja el
/// formulario listo para la siguiente acción. La API decide si la acción se puede registrar.
/// </summary>
public sealed class AccionPreventivaModel(IConsultasService consultas, IAgendaService agenda, RelojHospital reloj) : PageModel
{
    public const string AccionRegistrada = "Acción preventiva registrada.";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveConsulta { get; set; }

    [BindProperty]
    public EntradaAccionPreventiva Entrada { get; set; } = new();

    public List<SelectListItem> Tipos { get; } = OpcionesLista.Desde(EntradaAccionPreventiva.Tipos);

    /// <summary>La cita de la consulta en la agenda de hoy del médico; nula si no está en ella.</summary>
    public CitaAgendaModel? Cita { get; private set; }

    /// <summary>Confirmación de la última acción; vacía mientras no se registre ninguna.</summary>
    public string? Confirmacion { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => CargarCitaAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await consultas.RegistrarAccionPreventivaAsync(ClaveConsulta, Entrada.AAccion(), cancellationToken);
            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
            if (resultado.EsExito)
            {
                // El formulario queda vacío para la siguiente acción.
                Confirmacion = AccionRegistrada;
                ModelState.Clear();
                Entrada = new EntradaAccionPreventiva();
            }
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

/// <summary>Acción preventiva que captura el médico; la API revisa que la detección traiga resultado y las reglas de la consulta.</summary>
public sealed class EntradaAccionPreventiva
{
    public const string Orientacion = "ORIENTACION";
    public const string Vacunacion = "VACUNACION";
    public const string Deteccion = "DETECCION";
    public const int LongitudDescripcion = 500;
    public const int LongitudResultado = 200;

    /// <summary>Opciones del tipo: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Tipos = new()
    {
        [Orientacion] = "Orientación",
        [Vacunacion] = "Vacunación",
        [Deteccion] = "Detección",
    };

    [Display(Name = "Tipo")]
    [Required(ErrorMessage = "Elige el tipo de acción.")]
    public string? Tipo { get; set; }

    [Display(Name = "Descripción")]
    [Required(ErrorMessage = "Captura la descripción de la acción.")]
    [MaxLength(LongitudDescripcion, ErrorMessage = "La descripción admite hasta {1} caracteres.")]
    public string? Descripcion { get; set; }

    [Display(Name = "Resultado (solo en detección)")]
    [MaxLength(LongitudResultado, ErrorMessage = "El resultado admite hasta {1} caracteres.")]
    public string? Resultado { get; set; }

    /// <summary>El cuerpo para la API; solo se llama con la entrada válida.</summary>
    public RegistrarAccionPreventivaModel AAccion() => new()
    {
        Tipo = Tipo!,
        Descripcion = Descripcion!,
        Resultado = Resultado,
    };
}
