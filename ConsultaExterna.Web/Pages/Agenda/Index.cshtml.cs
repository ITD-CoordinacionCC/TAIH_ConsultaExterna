using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Agenda;

/// <summary>
/// CU-08 · Consultar agenda del médico. Abre con la fecha de hoy del reloj del hospital. Desde cada
/// cita en espera se inicia su consulta (CU-09), y desde cada cita en consulta se registran sus
/// diagnósticos (CU-10) y acciones preventivas (CU-12) y, si es subsecuente, su nota de evolución
/// (CU-11). Desde cualquier cita se abre el historial de su paciente (CU-13).
/// </summary>
public sealed class AgendaModel(IAgendaService agenda, RelojHospital reloj) : PageModel
{
    public const string SinCitas = "No tienes citas en esta fecha.";
    public const string SinLlegada = "—";
    private const string EnEspera = "EN_ESPERA";
    private const string EnConsulta = "EN_CONSULTA";
    private const string Atendida = "ATENDIDA";
    private const string Subsecuente = "SUBSECUENTE";

    /// <summary>Texto de cada estado que manda la API.</summary>
    private static readonly Dictionary<string, string> Estados = new()
    {
        ["AGENDADA"] = "Agendada",
        [EnEspera] = "En espera",
        [EnConsulta] = "En consulta",
        ["ATENDIDA"] = "Atendida",
    };

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Fecha")]
    public DateOnly? Fecha { get; set; }

    public List<CitaAgendaModel> Citas { get; private set; } = [];

    /// <summary>Mensaje que deja la página de origen, como "Consulta iniciada" (CU-09).</summary>
    [TempData]
    public string? Confirmacion { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Fecha ??= reloj.Hoy();
        var resultado = await agenda.ConsultarAsync(Fecha.Value, cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Citas = resultado.Datos!;
    }

    public static string Estado(CitaAgendaModel cita) => Estados.GetValueOrDefault(cita.Estado, cita.Estado);

    /// <summary>Solo de una cita en espera se puede iniciar la consulta (CU-09).</summary>
    public static bool PuedeIniciarConsulta(CitaAgendaModel cita) => cita.Estado == EnEspera;

    /// <summary>Solo en la consulta abierta de una cita en consulta se registran diagnósticos (CU-10) y acciones preventivas (CU-12).</summary>
    public static bool PuedeRegistrarEnConsulta(CitaAgendaModel cita) => cita.ClaveConsulta is not null && cita.Estado == EnConsulta;

    /// <summary>Solo la consulta subsecuente de una cita en consulta lleva nota de evolución (CU-11).</summary>
    public static bool PuedeRegistrarNota(CitaAgendaModel cita) => cita.TipoConsulta == Subsecuente && cita.Estado == EnConsulta;

    /// <summary>Solo la cita atendida, con su consulta cerrada, tiene hoja de indicaciones (CU-20).</summary>
    public static bool PuedeVerHoja(CitaAgendaModel cita) => cita.ClaveConsulta is not null && cita.Estado == Atendida;

    /// <summary>Hora local de llegada del paciente, o una raya si no ha llegado.</summary>
    public string Llegada(CitaAgendaModel cita) =>
        cita.LlegadaEn is { } llegada ? reloj.ALocal(llegada).ToString("HH:mm", CultureInfo.InvariantCulture) : SinLlegada;
}
