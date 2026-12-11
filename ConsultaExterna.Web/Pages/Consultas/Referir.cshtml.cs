using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-18 · Referir paciente a otro servicio. Se abre desde una cita en consulta de la agenda; muestra
/// al paciente si la consulta está en la agenda de hoy del médico, y después de cada referencia muestra
/// el folio del servicio destino y deja el formulario listo para la siguiente. La API decide si la
/// consulta admite la referencia y si el diagnóstico es de la consulta. Para Quirófano pide además el
/// procedimiento de su catálogo, el tipo de cirugía y la sangre; si el catálogo no carga, lo avisa.
/// </summary>
public sealed class ReferirModel(
    IConsultasService consultas,
    IAgendaService agenda,
    IProcedimientosQuirurgicosService procedimientos,
    RelojHospital reloj) : PageModel
{
    /// <summary>Confirmación de la última referencia: <c>{0}</c> es el destino, <c>{1}</c> su folio y <c>{2}</c> el de Consulta Externa.</summary>
    public const string PacienteReferido = "Paciente referido a {0} con el folio {1} (folio de Consulta Externa {2}).";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveConsulta { get; set; }

    [BindProperty]
    public EntradaReferencia Entrada { get; set; } = new();

    public List<SelectListItem> Destinos { get; } = OpcionesLista.Desde(EntradaReferencia.Destinos);

    public List<SelectListItem> Prioridades { get; } = OpcionesLista.Desde(EntradaReferencia.Prioridades);

    public List<SelectListItem> TiposCirugia { get; } = OpcionesLista.Desde(EntradaReferencia.TiposCirugia);

    public List<SelectListItem> ComponentesSangre { get; } = OpcionesLista.Desde(EntradaReferencia.ComponentesSangre);

    /// <summary>Procedimientos del catálogo de Quirófano; vacía si no cargó.</summary>
    public List<SelectListItem> Procedimientos { get; private set; } = [];

    /// <summary>Por qué no cargó el catálogo de Quirófano; nulo si cargó.</summary>
    public string? AvisoProcedimientos { get; private set; }

    /// <summary>La cita de la consulta en la agenda de hoy del médico; nula si no está en ella.</summary>
    public CitaAgendaModel? Cita { get; private set; }

    /// <summary>Confirmación de la última referencia; vacía mientras no se emita ninguna.</summary>
    public string? Confirmacion { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => CargarAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await consultas.ReferirPacienteAsync(ClaveConsulta, Entrada.AReferencia(), cancellationToken);
            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
            if (resultado.EsExito)
            {
                // El formulario queda vacío para la siguiente referencia.
                var referencia = resultado.Datos!;
                Confirmacion = string.Format(
                    CultureInfo.InvariantCulture,
                    PacienteReferido,
                    EntradaReferencia.Destinos[referencia.ServicioDestino],
                    referencia.FolioDestino,
                    referencia.Folio);
                ModelState.Clear();
                Entrada = new EntradaReferencia();
            }
        }

        await CargarAsync(cancellationToken);
        return Page();
    }

    /// <summary>
    /// Busca la consulta en la agenda de hoy para mostrar al paciente (si la agenda falla, su error se
    /// muestra) y carga el catálogo de Quirófano (si falla, se avisa sin impedir referir a otro destino).
    /// </summary>
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        var deHoy = await agenda.ConsultarAsync(reloj.Hoy(), cancellationToken);
        deHoy.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Cita = deHoy.Datos!.Find(cita => Nullable.Equals(cita.ClaveConsulta, ClaveConsulta));
        var catalogo = await procedimientos.ListarAsync(cancellationToken);
        Procedimientos = catalogo.Datos!.ConvertAll(procedimiento =>
            new SelectListItem($"{procedimiento.ClaveProcedimiento} · {procedimiento.Nombre}", procedimiento.ClaveProcedimiento));
        AvisoProcedimientos = catalogo.EsExito ? null : string.Join(" ", catalogo.Errores);
    }
}

/// <summary>
/// Referencia que captura el médico; la API revisa las reglas de la consulta y el diagnóstico. Los datos
/// de la cirugía solo se piden y se envían si el destino es Quirófano.
/// </summary>
public sealed class EntradaReferencia : IValidatableObject
{
    public const string Quirofano = "QUIROFANO";
    public const string PisoHospitalario = "PISO_HOSPITALARIO";
    public const string Urgencias = "URGENCIAS";
    public const string TrabajoSocial = "TRABAJO_SOCIAL";
    public const string Ordinaria = "ORDINARIA";
    public const string Preferente = "PREFERENTE";
    public const string Urgente = "URGENTE";
    public const int LongitudMotivo = 500;
    public const int LongitudCodigo = 10;
    public const int UnidadesMaximas = 20;
    public const string Electiva = "ELECTIVA";
    public const string Eritrocitos = "ERITROCITOS";

    /// <summary>Opciones del servicio destino: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Destinos = new()
    {
        [Quirofano] = "Quirófano",
        [PisoHospitalario] = "Piso Hospitalario",
        [Urgencias] = "Urgencias",
        [TrabajoSocial] = "Trabajo Social",
    };

    /// <summary>Opciones de la prioridad: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Prioridades = new()
    {
        [Ordinaria] = "Ordinaria",
        [Preferente] = "Preferente",
        [Urgente] = "Urgente",
    };

    /// <summary>Opciones del tipo de cirugía para Quirófano.</summary>
    public static readonly Dictionary<string, string> TiposCirugia = new()
    {
        [Electiva] = "Electiva",
        ["URGENTE"] = "Urgente",
        ["EMERGENCIA"] = "Emergencia",
    };

    /// <summary>Opciones del componente sanguíneo para Quirófano.</summary>
    public static readonly Dictionary<string, string> ComponentesSangre = new()
    {
        [Eritrocitos] = "Eritrocitos",
        ["PLASMA_FRESCO_CONGELADO"] = "Plasma fresco congelado",
        ["PLAQUETAS"] = "Plaquetas",
        ["CRIOPRECIPITADO"] = "Crioprecipitado",
    };

    [Display(Name = "Servicio destino")]
    [Required(ErrorMessage = "Elige el servicio destino.")]
    public string? ServicioDestino { get; set; }

    [Display(Name = "Diagnóstico que la justifica (código CIE-10)")]
    [Required(ErrorMessage = "Captura el código CIE-10 del diagnóstico.")]
    [MaxLength(LongitudCodigo, ErrorMessage = "El código CIE-10 admite hasta {1} caracteres.")]
    public string? CodigoCie10 { get; set; }

    [Display(Name = "Prioridad")]
    [Required(ErrorMessage = "Elige la prioridad.")]
    public string? Prioridad { get; set; }

    [Display(Name = "Motivo")]
    [Required(ErrorMessage = "Captura el motivo de la referencia.")]
    [MaxLength(LongitudMotivo, ErrorMessage = "El motivo admite hasta {1} caracteres.")]
    public string? Motivo { get; set; }

    [Display(Name = "Procedimiento")]
    public string? ClaveProcedimiento { get; set; }

    [Display(Name = "Tipo de cirugía")]
    public string? TipoCirugia { get; set; }

    [Display(Name = "Requiere sangre")]
    public bool RequiereSangre { get; set; }

    [Display(Name = "Componente sanguíneo")]
    public string? ComponenteSangre { get; set; }

    [Display(Name = "Unidades")]
    [Range(1, UnidadesMaximas, ErrorMessage = "Las unidades de sangre van de {1} a {2}.")]
    public int? UnidadesSangre { get; set; }

    /// <summary>Para Quirófano: el procedimiento, el tipo de cirugía y, si requiere sangre, el componente y las unidades.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ServicioDestino != Quirofano)
        {
            yield break;
        }

        if (ClaveProcedimiento is null || TipoCirugia is null)
        {
            yield return new ValidationResult("Para Quirófano elige el procedimiento y el tipo de cirugía.", [nameof(ClaveProcedimiento)]);
        }

        if (RequiereSangre && (ComponenteSangre is null || UnidadesSangre is null))
        {
            yield return new ValidationResult("Si la cirugía requiere sangre, elige el componente y las unidades.", [nameof(ComponenteSangre)]);
        }
    }

    /// <summary>El cuerpo para la API; solo se llama con la entrada válida.</summary>
    public ReferirPacienteModel AReferencia() => new()
    {
        ServicioDestino = ServicioDestino!,
        Motivo = Motivo!,
        CodigoCie10 = CodigoCie10!,
        Prioridad = Prioridad!,
        Cirugia = ServicioDestino == Quirofano ? Cirugia() : null,
    };

    /// <summary>Sin sangre, el componente y las unidades no viajan aunque se hayan capturado.</summary>
    private DatosCirugiaModel Cirugia() => new()
    {
        ClaveProcedimiento = ClaveProcedimiento!,
        TipoCirugia = TipoCirugia!,
        RequiereSangre = RequiereSangre,
        ComponenteSangre = RequiereSangre ? ComponenteSangre : null,
        UnidadesSangre = RequiereSangre ? UnidadesSangre : null,
    };
}
