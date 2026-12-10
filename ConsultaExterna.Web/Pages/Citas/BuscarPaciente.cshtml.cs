using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>CU-03 · Buscar paciente derechohabiente (recepción).</summary>
public sealed class BuscarPacienteModel(IPacientesService pacientes) : PageModel
{
    [BindProperty(SupportsGet = true)]
    [Display(Name = "CURP")]
    [Required(ErrorMessage = "Captura la CURP.")]
    public string? Curp { get; set; }

    /// <summary>Paciente encontrado; nulo mientras no se busque o si la búsqueda falló.</summary>
    public PacienteModel? Paciente { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // Al abrir la página sin buscar solo se muestra el formulario, sin errores.
        var sinBusqueda = Request.Query.Count == 0;
        if (sinBusqueda)
        {
            ModelState.Clear();
        }

        if (sinBusqueda || !ModelState.IsValid)
        {
            return;
        }

        // La API valida el formato; aquí solo se quitan espacios y se pasa a mayúsculas, como en la CURP impresa.
        var resultado = await pacientes.BuscarPorCurpAsync(Curp!.Trim().ToUpperInvariant(), cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Paciente = resultado.Datos;
    }
}
