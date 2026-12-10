using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-10 · Registrar diagnóstico. Se abre desde una cita en consulta de la agenda; muestra al
/// paciente si la consulta está en la agenda de hoy del médico, y después de cada registro deja el
/// formulario listo para el siguiente. La API decide si el diagnóstico se puede registrar.
/// </summary>
public sealed class DiagnosticoModel(
    IConsultasService consultas,
    ICie10Service cie10,
    IAgendaService agenda,
    RelojHospital reloj) : PageModel
{
    public const string DiagnosticoRegistrado = "Diagnóstico registrado: ";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveConsulta { get; set; }

    [BindProperty]
    public EntradaDiagnostico Entrada { get; set; } = new();

    /// <summary>La cita de la consulta en la agenda de hoy del médico; nula si no está en ella.</summary>
    public CitaAgendaModel? Cita { get; private set; }

    /// <summary>Opciones del catálogo CIE-10: "código · descripción" y el código.</summary>
    public List<SelectListItem> Codigos { get; private set; } = [];

    public List<SelectListItem> Tipos { get; } = OpcionesLista.Desde(EntradaDiagnostico.Tipos);

    public List<SelectListItem> Certezas { get; } = OpcionesLista.Desde(EntradaDiagnostico.Certezas);

    /// <summary>Confirmación del último diagnóstico; vacía mientras no se registre ninguno.</summary>
    public string? Confirmacion { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => CargarAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await consultas.RegistrarDiagnosticoAsync(ClaveConsulta, Entrada.ADiagnostico(), cancellationToken);
            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
            if (resultado.EsExito)
            {
                // El formulario queda vacío para el siguiente diagnóstico.
                Confirmacion = Confirmar(resultado.Datos!);
                ModelState.Clear();
                Entrada = new EntradaDiagnostico();
            }
        }

        await CargarAsync(cancellationToken);
        return Page();
    }

    private static string Confirmar(DiagnosticoRegistradoModel diagnostico) =>
        $"{DiagnosticoRegistrado}{diagnostico.CodigoCie10} · {diagnostico.Descripcion}";

    /// <summary>El catálogo para la lista y la cita de la consulta en la agenda de hoy; los errores de la API se muestran.</summary>
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        var catalogo = await cie10.ListarAsync(cancellationToken);
        catalogo.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Codigos = catalogo.Datos!.ConvertAll(codigo => new SelectListItem($"{codigo.Codigo} · {codigo.Descripcion}", codigo.Codigo));

        var deHoy = await agenda.ConsultarAsync(reloj.Hoy(), cancellationToken);
        deHoy.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Cita = deHoy.Datos!.Find(cita => Nullable.Equals(cita.ClaveConsulta, ClaveConsulta));
    }
}

/// <summary>Diagnóstico que captura el médico; la API revisa que el código exista y las reglas de la consulta.</summary>
public sealed class EntradaDiagnostico
{
    public const string Principal = "PRINCIPAL";
    public const string Secundario = "SECUNDARIO";
    public const string Presuntivo = "PRESUNTIVO";
    public const string Definitivo = "DEFINITIVO";
    public const int LongitudObservaciones = 500;

    /// <summary>Opciones del tipo: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Tipos = new()
    {
        [Principal] = "Principal",
        [Secundario] = "Secundario",
    };

    /// <summary>Opciones de la certeza: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Certezas = new()
    {
        [Presuntivo] = "Presuntivo",
        [Definitivo] = "Definitivo",
    };

    [Display(Name = "Diagnóstico (CIE-10)")]
    [Required(ErrorMessage = "Elige el diagnóstico.")]
    public string? CodigoCie10 { get; set; }

    [Display(Name = "Tipo")]
    [Required(ErrorMessage = "Elige el tipo de diagnóstico.")]
    public string? Tipo { get; set; }

    [Display(Name = "Certeza")]
    [Required(ErrorMessage = "Elige la certeza del diagnóstico.")]
    public string? Certeza { get; set; }

    [Display(Name = "Observaciones")]
    [MaxLength(LongitudObservaciones, ErrorMessage = "Las observaciones admiten hasta {1} caracteres.")]
    public string? Observaciones { get; set; }

    /// <summary>El cuerpo para la API; solo se llama con la entrada válida.</summary>
    public RegistrarDiagnosticoModel ADiagnostico() => new()
    {
        CodigoCie10 = CodigoCie10!,
        Tipo = Tipo!,
        Certeza = Certeza!,
        Observaciones = Observaciones,
    };
}
