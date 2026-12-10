using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-09 · Iniciar consulta. Se abre desde una cita en espera de la agenda; muestra al paciente si la
/// cita está en la agenda de hoy del médico, y al guardar regresa a la agenda. La API decide si la
/// cita se puede atender.
/// </summary>
public sealed class IniciarModel(IConsultasService consultas, IAgendaService agenda, RelojHospital reloj) : PageModel
{
    public const string ConsultaIniciada = "Consulta iniciada";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveCita { get; set; }

    [BindProperty]
    public EntradaConsulta Entrada { get; set; } = new();

    public List<SelectListItem> Tipos { get; } = OpcionesLista.Desde(EntradaConsulta.Tipos);

    /// <summary>La cita en la agenda de hoy del médico; nula si no está en ella.</summary>
    public CitaAgendaModel? Cita { get; private set; }

    /// <summary>Mensaje para la agenda al volver a ella.</summary>
    [TempData]
    public string? Confirmacion { get; set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => CargarCitaAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await consultas.IniciarAsync(Entrada.AConsulta(ClaveCita), cancellationToken);
            if (resultado.EsExito)
            {
                Confirmacion = ConsultaIniciada;
                return RedirectToPage(Paginas.Agenda);
            }

            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        }

        await CargarCitaAsync(cancellationToken);
        return Page();
    }

    /// <summary>Busca la cita en la agenda de hoy para mostrar al paciente; si la agenda falla, su error se muestra y la lista llega vacía.</summary>
    private async Task CargarCitaAsync(CancellationToken cancellationToken)
    {
        var deHoy = await agenda.ConsultarAsync(reloj.Hoy(), cancellationToken);
        deHoy.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Cita = deHoy.Datos!.Find(cita => cita.Clave == ClaveCita);
    }
}

/// <summary>
/// Valoración inicial que captura el médico. Los límites repiten los de la API para avisar antes de
/// enviar; la API vuelve a validar, también que la diastólica sea menor que la sistólica.
/// </summary>
public sealed class EntradaConsulta
{
    public const string PrimeraVez = "PRIMERA_VEZ";
    public const string Subsecuente = "SUBSECUENTE";

    // Largos y límites de captura; son los de la API. Los decimales van como texto porque así los
    // recibe Range con typeof(decimal).
    public const int LongitudMotivo = 500;
    public const int LongitudTextoClinico = 2000;
    public const int TensionSistolicaMinima = 50;
    public const int TensionSistolicaMaxima = 260;
    public const int TensionDiastolicaMinima = 30;
    public const int TensionDiastolicaMaxima = 160;
    public const int FrecuenciaCardiacaMinima = 20;
    public const int FrecuenciaCardiacaMaxima = 250;
    public const int FrecuenciaRespiratoriaMinima = 5;
    public const int FrecuenciaRespiratoriaMaxima = 60;
    public const string TemperaturaMinima = "30.0";
    public const string TemperaturaMaxima = "45.0";
    public const int SaturacionOxigenoMinima = 50;
    public const int SaturacionOxigenoMaxima = 100;
    public const string PesoMinimoKg = "0.5";
    public const string PesoMaximoKg = "350";
    public const int TallaMinimaCm = 30;
    public const int TallaMaximaCm = 250;

    /// <summary>Opciones del tipo de consulta: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Tipos = new()
    {
        [PrimeraVez] = "Primera vez",
        [Subsecuente] = "Subsecuente",
    };

    [Display(Name = "Tipo de consulta")]
    [Required(ErrorMessage = "Elige el tipo de consulta.")]
    public string? TipoConsulta { get; set; }

    [Display(Name = "Motivo de consulta")]
    [Required(ErrorMessage = "Captura el motivo de consulta.")]
    [MaxLength(LongitudMotivo, ErrorMessage = "El motivo admite hasta {1} caracteres.")]
    public string? MotivoConsulta { get; set; }

    [Display(Name = "Padecimiento actual")]
    [Required(ErrorMessage = "Captura el padecimiento actual.")]
    [MaxLength(LongitudTextoClinico, ErrorMessage = "El padecimiento admite hasta {1} caracteres.")]
    public string? PadecimientoActual { get; set; }

    [Display(Name = "Tensión arterial sistólica (mmHg)")]
    [Required(ErrorMessage = "Captura la tensión arterial sistólica.")]
    [Range(TensionSistolicaMinima, TensionSistolicaMaxima, ErrorMessage = "La tensión arterial sistólica debe estar entre {1} y {2} mmHg.")]
    public short? TensionArterialSistolica { get; set; }

    [Display(Name = "Tensión arterial diastólica (mmHg)")]
    [Required(ErrorMessage = "Captura la tensión arterial diastólica.")]
    [Range(TensionDiastolicaMinima, TensionDiastolicaMaxima, ErrorMessage = "La tensión arterial diastólica debe estar entre {1} y {2} mmHg.")]
    public short? TensionArterialDiastolica { get; set; }

    [Display(Name = "Frecuencia cardiaca (lpm)")]
    [Required(ErrorMessage = "Captura la frecuencia cardiaca.")]
    [Range(FrecuenciaCardiacaMinima, FrecuenciaCardiacaMaxima, ErrorMessage = "La frecuencia cardiaca debe estar entre {1} y {2} lpm.")]
    public short? FrecuenciaCardiaca { get; set; }

    [Display(Name = "Frecuencia respiratoria (rpm)")]
    [Required(ErrorMessage = "Captura la frecuencia respiratoria.")]
    [Range(FrecuenciaRespiratoriaMinima, FrecuenciaRespiratoriaMaxima, ErrorMessage = "La frecuencia respiratoria debe estar entre {1} y {2} rpm.")]
    public short? FrecuenciaRespiratoria { get; set; }

    [Display(Name = "Temperatura (°C)")]
    [Required(ErrorMessage = "Captura la temperatura.")]
    [Range(typeof(decimal), TemperaturaMinima, TemperaturaMaxima, ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La temperatura debe estar entre {1} y {2} °C.")]
    public decimal? Temperatura { get; set; }

    [Display(Name = "Saturación de oxígeno (%)")]
    [Required(ErrorMessage = "Captura la saturación de oxígeno.")]
    [Range(SaturacionOxigenoMinima, SaturacionOxigenoMaxima, ErrorMessage = "La saturación de oxígeno debe estar entre {1} y {2} %.")]
    public short? SaturacionOxigeno { get; set; }

    [Display(Name = "Peso (kg)")]
    [Required(ErrorMessage = "Captura el peso.")]
    [Range(typeof(decimal), PesoMinimoKg, PesoMaximoKg, ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El peso debe estar entre {1} y {2} kg.")]
    public decimal? PesoKg { get; set; }

    [Display(Name = "Talla (cm)")]
    [Required(ErrorMessage = "Captura la talla.")]
    [Range(TallaMinimaCm, TallaMaximaCm, ErrorMessage = "La talla debe estar entre {1} y {2} cm.")]
    public short? TallaCm { get; set; }

    [Display(Name = "Exploración física")]
    [Required(ErrorMessage = "Captura la exploración física.")]
    [MaxLength(LongitudTextoClinico, ErrorMessage = "La exploración física admite hasta {1} caracteres.")]
    public string? ExploracionFisica { get; set; }

    /// <summary>El cuerpo para la API; solo se llama con la entrada válida.</summary>
    public IniciarConsultaModel AConsulta(Guid claveCita) => new()
    {
        ClaveCita = claveCita,
        TipoConsulta = TipoConsulta!,
        MotivoConsulta = MotivoConsulta!,
        PadecimientoActual = PadecimientoActual!,
        SignosVitales = new SignosVitalesModel
        {
            TensionArterialSistolica = TensionArterialSistolica!.Value,
            TensionArterialDiastolica = TensionArterialDiastolica!.Value,
            FrecuenciaCardiaca = FrecuenciaCardiaca!.Value,
            FrecuenciaRespiratoria = FrecuenciaRespiratoria!.Value,
            Temperatura = Temperatura!.Value,
            SaturacionOxigeno = SaturacionOxigeno!.Value,
            PesoKg = PesoKg!.Value,
            TallaCm = TallaCm!.Value,
        },
        ExploracionFisica = ExploracionFisica!,
    };
}
