using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>
/// CU-07 · Registrar llegada del paciente (recepción). Se busca al paciente por su CURP, con sus
/// citas agendadas de hoy, y se elige la cita a la que llegó.
/// </summary>
public sealed class LlegadaModel(IPacientesService pacientes, ICitasService citas) : PageModel
{
    public const string LlegadaRegistrada = "Llegada registrada: el paciente quedó en espera.";

    [BindProperty(SupportsGet = true)]
    [Display(Name = "CURP")]
    [Required(ErrorMessage = "Captura la CURP.")]
    public string? Curp { get; set; }

    [BindProperty]
    public EntradaLlegada Entrada { get; set; } = new();

    /// <summary>Paciente encontrado; nulo mientras no se busque o si la búsqueda falló.</summary>
    public PacienteModel? Paciente { get; private set; }

    /// <summary>Citas agendadas de hoy del paciente encontrado.</summary>
    public List<CitaModel> Citas { get; private set; } = [];

    /// <summary>Confirmación de la llegada; vacía mientras no se registre ninguna.</summary>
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
            var resultado = await citas.RegistrarLlegadaAsync(Entrada.ClaveCita!.Value, cancellationToken);
            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
            Confirmacion = resultado.EsExito ? LlegadaRegistrada : null;
        }

        // Se vuelve a buscar para mostrar las citas de hoy que siguen agendadas.
        await CargarAsync(cancellationToken);
        return Page();
    }

    /// <summary>Si la CURP es válida, el paciente y sus citas agendadas de hoy.</summary>
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        if (ModelState.GetFieldValidationState(nameof(Curp)) != ModelValidationState.Valid)
        {
            return;
        }

        // La API valida el formato; aquí solo se quitan espacios y se pasa a mayúsculas, como en la CURP impresa.
        var paciente = await pacientes.BuscarPorCurpAsync(Curp!.Trim().ToUpperInvariant(), cancellationToken);
        paciente.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Paciente = paciente.Datos;
        if (Paciente is null)
        {
            return;
        }

        var deHoy = await citas.ListarDePacienteAsync(Paciente.Clave, soloHoy: true, cancellationToken);
        deHoy.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Citas = deHoy.Datos!;
    }
}

/// <summary>La cita de hoy a la que llegó el paciente.</summary>
public sealed class EntradaLlegada
{
    [Display(Name = "Cita")]
    [Required(ErrorMessage = "Elige la cita.")]
    public Guid? ClaveCita { get; set; }
}
