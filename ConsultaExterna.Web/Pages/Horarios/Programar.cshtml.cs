using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Horarios;

/// <summary>CU-01 · Programar horario de atención (jefe de servicio).</summary>
public sealed class ProgramarModel(
    IMedicosService medicos,
    IConsultoriosService consultorios,
    IHorariosService horarios) : PageModel
{
    [BindProperty]
    public EntradaHorario Entrada { get; set; } = new();

    public List<SelectListItem> Medicos { get; private set; } = [];

    public List<SelectListItem> Consultorios { get; private set; } = [];

    /// <summary>Confirmación del horario programado; vacía mientras no se programe ninguno.</summary>
    public string? Confirmacion { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => CargarCatalogosAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        await CargarCatalogosAsync(cancellationToken);
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await horarios.ProgramarAsync(Entrada.AModelo(), cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Confirmacion = resultado.EsExito ? Confirmar(resultado.Datos!) : null;
        return Page();
    }

    private async Task CargarCatalogosAsync(CancellationToken cancellationToken)
    {
        var listaMedicos = await medicos.ListarAsync(cancellationToken);
        var listaConsultorios = await consultorios.ListarAsync(cancellationToken);
        listaMedicos.Errores.Concat(listaConsultorios.Errores).ToList()
            .ForEach(error => ModelState.AddModelError(string.Empty, error));
        Medicos = listaMedicos.Datos!.ConvertAll(medico =>
            new SelectListItem($"{medico.Nombre} · {medico.Especialidad}", medico.Clave.ToString()));
        Consultorios = listaConsultorios.Datos!.ConvertAll(consultorio =>
            new SelectListItem(consultorio.Nombre, consultorio.Clave.ToString()));
    }

    private static string Confirmar(HorarioModel horario) => string.Create(
        CultureInfo.InvariantCulture,
        $"Horario programado: {horario.Medico.Nombre} en {horario.Consultorio.Nombre}, el {horario.Fecha:dd/MM/yyyy} " +
        $"de {horario.HoraInicio:HH\\:mm} a {horario.HoraFin:HH\\:mm}. " +
        $"Se generaron {horario.EspaciosGenerados} espacios de {horario.DuracionMinutos} minutos.");
}

public sealed class EntradaHorario
{
    public const int DuracionMinimaMinutos = 1;
    public const int DuracionMaximaMinutos = 24 * 60;

    [Display(Name = "Médico")]
    [Required(ErrorMessage = "Elige el médico.")]
    public Guid? ClaveMedico { get; set; }

    [Display(Name = "Consultorio")]
    [Required(ErrorMessage = "Elige el consultorio.")]
    public Guid? ClaveConsultorio { get; set; }

    [Display(Name = "Fecha")]
    [Required(ErrorMessage = "Captura la fecha.")]
    public DateOnly? Fecha { get; set; }

    [Display(Name = "Hora de inicio")]
    [Required(ErrorMessage = "Captura la hora de inicio.")]
    public TimeOnly? HoraInicio { get; set; }

    [Display(Name = "Hora de fin")]
    [Required(ErrorMessage = "Captura la hora de fin.")]
    public TimeOnly? HoraFin { get; set; }

    [Display(Name = "Duración de cada espacio (minutos)")]
    [Required(ErrorMessage = "Captura la duración de cada espacio.")]
    [Range(DuracionMinimaMinutos, DuracionMaximaMinutos, ErrorMessage = "La duración debe estar entre {1} y {2} minutos.")]
    public int? DuracionMinutos { get; set; }

    public ProgramarHorarioModel AModelo() => new()
    {
        ClaveMedico = ClaveMedico!.Value,
        ClaveConsultorio = ClaveConsultorio!.Value,
        Fecha = Fecha!.Value,
        HoraInicio = HoraInicio!.Value,
        HoraFin = HoraFin!.Value,
        DuracionMinutos = DuracionMinutos!.Value,
    };
}
