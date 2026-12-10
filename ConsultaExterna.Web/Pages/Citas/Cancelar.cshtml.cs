using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>
/// CU-06 · Cancelar cita (recepción). Se busca al paciente por su CURP, con todas sus citas
/// agendadas, y se elige la que se cancela con su motivo.
/// </summary>
public sealed class CancelarModel(IPacientesService pacientes, ICitasService citas) : PageModel
{
    public const string CitaCancelada = "Cita cancelada: su espacio quedó libre.";

    [BindProperty(SupportsGet = true)]
    [Display(Name = "CURP")]
    [Required(ErrorMessage = "Captura la CURP.")]
    public string? Curp { get; set; }

    [BindProperty]
    public EntradaCancelacion Entrada { get; set; } = new();

    /// <summary>Paciente encontrado; nulo mientras no se busque o si la búsqueda falló.</summary>
    public PacienteModel? Paciente { get; private set; }

    /// <summary>Citas agendadas del paciente encontrado, de cualquier fecha.</summary>
    public List<CitaModel> Citas { get; private set; } = [];

    /// <summary>Confirmación de la cancelación; vacía mientras no se cancele ninguna.</summary>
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
            var resultado = await citas.CancelarAsync(Entrada.ClaveCita!.Value, Entrada.Motivo!, cancellationToken);
            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
            Confirmacion = resultado.EsExito ? CitaCancelada : null;
        }

        // Se vuelve a buscar para mostrar las citas que siguen agendadas, ya sin la cancelada.
        await CargarAsync(cancellationToken);
        return Page();
    }

    /// <summary>Si la CURP es válida, el paciente y todas sus citas agendadas.</summary>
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

        var agendadas = await citas.ListarDePacienteAsync(Paciente.Clave, soloHoy: false, cancellationToken);
        agendadas.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Citas = agendadas.Datos!;
    }
}

/// <summary>La cita que se cancela y el motivo.</summary>
public sealed class EntradaCancelacion
{
    public const int MotivoMaximo = 200;

    [Display(Name = "Cita")]
    [Required(ErrorMessage = "Elige la cita.")]
    public Guid? ClaveCita { get; set; }

    [Display(Name = "Motivo de la cancelación")]
    [Required(ErrorMessage = "Captura el motivo.")]
    [MaxLength(MotivoMaximo, ErrorMessage = "El motivo admite como máximo {1} caracteres.")]
    public string? Motivo { get; set; }
}
