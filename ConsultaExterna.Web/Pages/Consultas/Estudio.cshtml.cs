using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-14 · Solicitar estudio de imagen. Se abre desde una cita en consulta de la agenda; muestra al
/// paciente si la consulta está en la agenda de hoy del médico, y después de cada solicitud muestra el
/// folio de Imagenología y deja el formulario listo para el siguiente estudio. La API decide si la
/// consulta admite el estudio.
/// </summary>
public sealed class EstudioModel(IConsultasService consultas, IAgendaService agenda, RelojHospital reloj) : PageModel
{
    /// <summary>Confirmación de la última solicitud: <c>{0}</c> es el folio de Imagenología.</summary>
    public const string EstudioSolicitado = "Estudio solicitado a Imagenología con el folio {0}.";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveConsulta { get; set; }

    [BindProperty]
    public EntradaEstudio Entrada { get; set; } = new();

    public List<SelectListItem> Tipos { get; } = OpcionesLista.Desde(EntradaEstudio.Tipos);

    public List<SelectListItem> Prioridades { get; } = OpcionesLista.Desde(EntradaEstudio.Prioridades);

    /// <summary>La cita de la consulta en la agenda de hoy del médico; nula si no está en ella.</summary>
    public CitaAgendaModel? Cita { get; private set; }

    /// <summary>Confirmación de la última solicitud; vacía mientras no se solicite ninguna.</summary>
    public string? Confirmacion { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => CargarCitaAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await consultas.SolicitarEstudioAsync(ClaveConsulta, Entrada.AEstudio(), cancellationToken);
            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
            if (resultado.EsExito)
            {
                // El formulario queda vacío para el siguiente estudio.
                Confirmacion = string.Format(CultureInfo.InvariantCulture, EstudioSolicitado, resultado.Datos!.FolioImagenologia);
                ModelState.Clear();
                Entrada = new EntradaEstudio();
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

/// <summary>Estudio que captura el médico; la API revisa las reglas de la consulta.</summary>
public sealed class EntradaEstudio
{
    public const string Radiografia = "RADIOGRAFIA";
    public const string Ultrasonido = "ULTRASONIDO";
    public const string Tomografia = "TOMOGRAFIA";
    public const string Resonancia = "RESONANCIA";
    public const string Ordinaria = "ORDINARIA";
    public const string Preferente = "PREFERENTE";
    public const int LongitudRegion = 100;
    public const int LongitudJustificacion = 500;

    /// <summary>Opciones del tipo de estudio: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Tipos = new()
    {
        [Radiografia] = "Radiografía",
        [Ultrasonido] = "Ultrasonido",
        [Tomografia] = "Tomografía",
        [Resonancia] = "Resonancia magnética",
    };

    /// <summary>Opciones de la prioridad: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Prioridades = new()
    {
        [Ordinaria] = "Ordinaria",
        [Preferente] = "Preferente",
    };

    [Display(Name = "Tipo de estudio")]
    [Required(ErrorMessage = "Elige el tipo de estudio.")]
    public string? TipoEstudio { get; set; }

    [Display(Name = "Región anatómica")]
    [Required(ErrorMessage = "Captura la región anatómica.")]
    [MaxLength(LongitudRegion, ErrorMessage = "La región anatómica admite hasta {1} caracteres.")]
    public string? RegionAnatomica { get; set; }

    [Display(Name = "Justificación clínica")]
    [Required(ErrorMessage = "Captura la justificación clínica.")]
    [MaxLength(LongitudJustificacion, ErrorMessage = "La justificación clínica admite hasta {1} caracteres.")]
    public string? JustificacionClinica { get; set; }

    [Display(Name = "Prioridad")]
    [Required(ErrorMessage = "Elige la prioridad.")]
    public string? Prioridad { get; set; }

    /// <summary>El cuerpo para la API; solo se llama con la entrada válida.</summary>
    public SolicitarEstudioModel AEstudio() => new()
    {
        TipoEstudio = TipoEstudio!,
        RegionAnatomica = RegionAnatomica!,
        JustificacionClinica = JustificacionClinica!,
        Prioridad = Prioridad!,
    };
}
