using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-17 · Emitir receta. Se abre desde una cita en consulta de la agenda; muestra al paciente si la
/// consulta está en la agenda de hoy del médico y ofrece cinco renglones para los medicamentos: los
/// vacíos no se envían. Al emitirla regresa a la agenda con los folios y el estado que dio Farmacia.
/// La API decide si la consulta admite la receta.
/// </summary>
public sealed class RecetarModel(IConsultasService consultas, IAgendaService agenda, RelojHospital reloj) : PageModel
{
    /// <summary>Confirmación para la agenda: <c>{0}</c> es el folio de la receta, <c>{1}</c> el de Farmacia y <c>{2}</c> su estado.</summary>
    public const string RecetaEmitida = "Receta {0} enviada a Farmacia con el folio {1}: {2}.";

    public const string SinPartidas = "Captura al menos un medicamento.";

    /// <summary>Renglones de la página; la API admite hasta cinco partidas.</summary>
    public const int Renglones = 5;

    [BindProperty(SupportsGet = true)]
    public Guid ClaveConsulta { get; set; }

    [BindProperty]
    public List<EntradaPartida> Partidas { get; set; } = [];

    /// <summary>La cita de la consulta en la agenda de hoy del médico; nula si no está en ella.</summary>
    public CitaAgendaModel? Cita { get; private set; }

    /// <summary>Mensaje para la agenda al volver a ella.</summary>
    [TempData]
    public string? Confirmacion { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Completar();
        await CargarCitaAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var capturadas = Partidas.FindAll(partida => !partida.Vacia);
        if (capturadas.Count == 0)
        {
            ModelState.AddModelError(string.Empty, SinPartidas);
        }

        if (ModelState.IsValid)
        {
            var resultado = await consultas.EmitirRecetaAsync(
                ClaveConsulta, new EmitirRecetaModel { Partidas = capturadas.ConvertAll(partida => partida.APartida()) }, cancellationToken);
            if (resultado.EsExito)
            {
                var receta = resultado.Datos!;
                Confirmacion = string.Format(
                    CultureInfo.InvariantCulture, RecetaEmitida, receta.Folio, receta.FolioFarmacia, TextoReceta.Estado(receta.Estado));
                return RedirectToPage(Paginas.Agenda);
            }

            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        }

        Completar();
        await CargarCitaAsync(cancellationToken);
        return Page();
    }

    /// <summary>Agrega renglones vacíos hasta tener <see cref="Renglones"/>.</summary>
    private void Completar() =>
        Partidas.AddRange(Enumerable.Range(0, Math.Max(0, Renglones - Partidas.Count)).Select(_ => new EntradaPartida()));

    /// <summary>Busca la consulta en la agenda de hoy para mostrar al paciente; si la agenda falla, su error se muestra y la lista llega vacía.</summary>
    private async Task CargarCitaAsync(CancellationToken cancellationToken)
    {
        var deHoy = await agenda.ConsultarAsync(reloj.Hoy(), cancellationToken);
        deHoy.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Cita = deHoy.Datos!.Find(cita => Nullable.Equals(cita.ClaveConsulta, ClaveConsulta));
    }
}

/// <summary>
/// Un renglón de la receta. Un renglón vacío se ignora; uno con algún dato exige todos. La API revisa
/// que el medicamento exista en Farmacia.
/// </summary>
public sealed class EntradaPartida : IValidatableObject
{
    public const int LongitudClave = 20;
    public const int LongitudDosis = 50;
    public const int FrecuenciaMaxima = 24;
    public const int DuracionMaxima = 365;
    public const int CantidadMaxima = 99;

    /// <summary>Opciones de la vía: el valor de la API y su texto.</summary>
    public static readonly Dictionary<string, string> Vias = new()
    {
        ["ORAL"] = "Oral",
        ["SUBLINGUAL"] = "Sublingual",
        ["INTRAVENOSA"] = "Intravenosa",
        ["INTRAMUSCULAR"] = "Intramuscular",
        ["SUBCUTANEA"] = "Subcutánea",
        ["TOPICA"] = "Tópica",
        ["INHALADA"] = "Inhalada",
        ["OFTALMICA"] = "Oftálmica",
        ["OTICA"] = "Ótica",
        ["NASAL"] = "Nasal",
        ["RECTAL"] = "Rectal",
        ["VAGINAL"] = "Vaginal",
    };

    /// <summary>La lista desplegable de la vía.</summary>
    public static readonly List<SelectListItem> OpcionesVia = OpcionesLista.Desde(Vias);

    [Display(Name = "Clave del medicamento")]
    [MaxLength(LongitudClave, ErrorMessage = "La clave del medicamento admite hasta {1} caracteres.")]
    public string? ClaveMedicamento { get; set; }

    [Display(Name = "Dosis")]
    [MaxLength(LongitudDosis, ErrorMessage = "La dosis admite hasta {1} caracteres.")]
    public string? Dosis { get; set; }

    [Display(Name = "Vía")]
    public string? ViaAdministracion { get; set; }

    [Display(Name = "Cada (horas)")]
    [Range(1, FrecuenciaMaxima, ErrorMessage = "La frecuencia va de {1} a {2} horas.")]
    public int? FrecuenciaHoras { get; set; }

    [Display(Name = "Días")]
    [Range(1, DuracionMaxima, ErrorMessage = "La duración va de {1} a {2} días.")]
    public int? DuracionDias { get; set; }

    [Display(Name = "Cantidad")]
    [Range(1, CantidadMaxima, ErrorMessage = "La cantidad va de {1} a {2}.")]
    public int? Cantidad { get; set; }

    /// <summary>El renglón no tiene ningún dato.</summary>
    public bool Vacia => Faltantes().Count == Campos.Count;

    /// <summary>Cada campo del renglón con el mensaje que se muestra si falta.</summary>
    private List<(string Campo, object? Valor, string Mensaje)> Campos =>
    [
        (nameof(ClaveMedicamento), ClaveMedicamento, "Captura la clave del medicamento."),
        (nameof(Dosis), Dosis, "Captura la dosis."),
        (nameof(ViaAdministracion), ViaAdministracion, "Elige la vía."),
        (nameof(FrecuenciaHoras), FrecuenciaHoras, "Captura cada cuántas horas."),
        (nameof(DuracionDias), DuracionDias, "Captura los días."),
        (nameof(Cantidad), Cantidad, "Captura la cantidad."),
    ];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) => Vacia
        ? []
        : Faltantes().Select(campo => new ValidationResult(campo.Mensaje, [campo.Campo]));

    /// <summary>La partida para la API; solo se llama con el renglón completo y válido.</summary>
    public PartidaRecetaModel APartida() => new()
    {
        ClaveMedicamento = ClaveMedicamento!,
        Dosis = Dosis!,
        ViaAdministracion = ViaAdministracion!,
        FrecuenciaHoras = FrecuenciaHoras!.Value,
        DuracionDias = DuracionDias!.Value,
        Cantidad = Cantidad!.Value,
    };

    private List<(string Campo, object? Valor, string Mensaje)> Faltantes() =>
        Campos.FindAll(campo => string.IsNullOrWhiteSpace(campo.Valor?.ToString()));
}
