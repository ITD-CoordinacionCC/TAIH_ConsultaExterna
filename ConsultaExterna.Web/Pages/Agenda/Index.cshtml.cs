using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Agenda;

/// <summary>CU-08 · Consultar agenda del médico. Abre con la fecha de hoy del reloj del hospital.</summary>
public sealed class AgendaModel(IAgendaService agenda, RelojHospital reloj) : PageModel
{
    public const string SinCitas = "No tienes citas en esta fecha.";
    public const string SinLlegada = "—";

    /// <summary>Texto de cada estado que manda la API.</summary>
    private static readonly Dictionary<string, string> Estados = new()
    {
        ["AGENDADA"] = "Agendada",
        ["EN_ESPERA"] = "En espera",
        ["EN_CONSULTA"] = "En consulta",
        ["ATENDIDA"] = "Atendida",
    };

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Fecha")]
    public DateOnly? Fecha { get; set; }

    public List<CitaAgendaModel> Citas { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Fecha ??= reloj.Hoy();
        var resultado = await agenda.ConsultarAsync(Fecha.Value, cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Citas = resultado.Datos!;
    }

    public static string Estado(CitaAgendaModel cita) => Estados.GetValueOrDefault(cita.Estado, cita.Estado);

    /// <summary>Hora local de llegada del paciente, o una raya si no ha llegado.</summary>
    public string Llegada(CitaAgendaModel cita) =>
        cita.LlegadaEn is { } llegada ? reloj.ALocal(llegada).ToString("HH:mm", CultureInfo.InvariantCulture) : SinLlegada;
}
