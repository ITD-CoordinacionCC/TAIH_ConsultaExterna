using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>
/// CU-04 · Agendar cita (recepción). Se busca al paciente por su CURP y los espacios libres por
/// especialidad y fecha; luego se elige el espacio y se captura el motivo.
/// </summary>
public sealed class AgendarModel(
    IEspecialidadesService especialidades,
    IPacientesService pacientes,
    IEspaciosService espacios,
    ICitasService citas) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public FiltroAgenda Filtro { get; set; } = new();

    [BindProperty]
    public EntradaCita Entrada { get; set; } = new();

    public List<SelectListItem> Especialidades { get; private set; } = [];

    /// <summary>Paciente encontrado; nulo mientras no se busque o si la búsqueda falló.</summary>
    public PacienteModel? Paciente { get; private set; }

    /// <summary>Espacios libres; vacía mientras no se busque o si la consulta falló.</summary>
    public List<EspacioDisponibleModel> Espacios { get; private set; } = [];

    /// <summary>Confirmación de la cita agendada; vacía mientras no se agende ninguna.</summary>
    public string? Confirmacion { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // Al abrir la página sin buscar solo se muestra el formulario, sin errores.
        if (Request.Query.Count == 0)
        {
            ModelState.Clear();
        }

        await CargarAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await citas.AgendarAsync(Entrada.AModelo(), cancellationToken);
            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
            Confirmacion = resultado.EsExito ? Confirmar(resultado.Datos!) : null;
        }

        // Se vuelve a buscar para mostrar los espacios que siguen libres.
        await CargarAsync(cancellationToken);
        return Page();
    }

    /// <summary>El catálogo de especialidades y, si la búsqueda es válida, el paciente y los espacios libres.</summary>
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        var listaEspecialidades = await especialidades.ListarAsync(cancellationToken);
        listaEspecialidades.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Especialidades = listaEspecialidades.Datos!.ConvertAll(especialidad =>
            new SelectListItem(especialidad.Nombre, especialidad.Clave.ToString()));
        if (ModelState.GetFieldValidationState(nameof(Filtro)) != ModelValidationState.Valid)
        {
            return;
        }

        // La API valida el formato; aquí solo se quitan espacios y se pasa a mayúsculas, como en la CURP impresa.
        var paciente = await pacientes.BuscarPorCurpAsync(Filtro.Curp!.Trim().ToUpperInvariant(), cancellationToken);
        var libres = await espacios.ConsultarDisponibilidadAsync(
            Filtro.ClaveEspecialidad!.Value, Filtro.Fecha!.Value, null, cancellationToken);
        paciente.Errores.Concat(libres.Errores).ToList().ForEach(error => ModelState.AddModelError(string.Empty, error));
        Paciente = paciente.Datos;
        Espacios = libres.Datos!;
    }

    private static string Confirmar(CitaModel cita) => string.Create(
        CultureInfo.InvariantCulture,
        $"Cita agendada el {cita.Fecha:dd/MM/yyyy} de {cita.HoraInicio:HH\\:mm} a {cita.HoraFin:HH\\:mm} " +
        $"con {cita.Medico.Nombre} en {cita.Consultorio.Nombre}.");
}

/// <summary>Búsqueda del paciente y de los espacios libres.</summary>
public sealed class FiltroAgenda
{
    [Display(Name = "CURP del paciente")]
    [Required(ErrorMessage = "Captura la CURP.")]
    public string? Curp { get; set; }

    [Display(Name = "Especialidad")]
    [Required(ErrorMessage = "Elige la especialidad.")]
    public Guid? ClaveEspecialidad { get; set; }

    [Display(Name = "Fecha")]
    [Required(ErrorMessage = "Captura la fecha.")]
    public DateOnly? Fecha { get; set; }
}

/// <summary>Cita por agendar: el paciente encontrado, el espacio elegido y el motivo.</summary>
public sealed class EntradaCita
{
    public const int MotivoMaximo = 200;

    [Required(ErrorMessage = "Busca al paciente.")]
    public Guid? ClavePaciente { get; set; }

    [Display(Name = "Espacio")]
    [Required(ErrorMessage = "Elige el espacio.")]
    public Guid? ClaveEspacio { get; set; }

    [Display(Name = "Motivo de la consulta")]
    [Required(ErrorMessage = "Captura el motivo.")]
    [MaxLength(MotivoMaximo, ErrorMessage = "El motivo admite como máximo {1} caracteres.")]
    public string? Motivo { get; set; }

    public AgendarCitaModel AModelo() => new()
    {
        ClavePaciente = ClavePaciente!.Value,
        ClaveEspacio = ClaveEspacio!.Value,
        Motivo = Motivo!,
    };
}
