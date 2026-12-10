using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>
/// Búsqueda común de las páginas de citas: el paciente por su CURP y los espacios libres de una
/// especialidad en una fecha.
/// </summary>
public abstract class BusquedaCitaModel(
    IEspecialidadesService especialidades,
    IPacientesService pacientes,
    IEspaciosService espacios) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public FiltroAgenda Filtro { get; set; } = new();

    public List<SelectListItem> Especialidades { get; private set; } = [];

    /// <summary>Paciente encontrado; nulo mientras no se busque o si la búsqueda falló.</summary>
    public PacienteModel? Paciente { get; private set; }

    /// <summary>Espacios libres; vacía mientras no se busque o si la consulta falló.</summary>
    public List<EspacioDisponibleModel> Espacios { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // Al abrir la página sin buscar solo se muestra el formulario, sin errores.
        if (Request.Query.Count == 0)
        {
            ModelState.Clear();
        }

        await CargarAsync(cancellationToken);
    }

    /// <summary>El catálogo de especialidades y, si la búsqueda es válida, el paciente y los espacios libres.</summary>
    protected async Task CargarAsync(CancellationToken cancellationToken)
    {
        var listaEspecialidades = await especialidades.ListarAsync(cancellationToken);
        AgregarErrores(listaEspecialidades.Errores);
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
        AgregarErrores([.. paciente.Errores, .. libres.Errores]);
        Paciente = paciente.Datos;
        Espacios = libres.Datos!;
        if (Paciente is not null)
        {
            await CargarDelPacienteAsync(Paciente, cancellationToken);
        }
    }

    /// <summary>Lo que la página necesita del paciente encontrado, además de sus datos.</summary>
    protected virtual Task CargarDelPacienteAsync(PacienteModel paciente, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected void AgregarErrores(List<string> errores) =>
        errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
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
