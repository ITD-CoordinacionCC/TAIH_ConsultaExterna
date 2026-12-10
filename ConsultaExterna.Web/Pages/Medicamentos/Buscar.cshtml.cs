using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Medicamentos;

/// <summary>CU-16 · Buscar medicamento del cuadro básico (médico), con su existencia en Farmacia.</summary>
public sealed class BuscarModel(IMedicamentosService medicamentos) : PageModel
{
    public const string SinResultados = "No hay medicamentos del cuadro básico con ese nombre.";

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Nombre genérico")]
    [Required(ErrorMessage = "Captura el nombre del medicamento.")]
    [MinLength(3, ErrorMessage = "Escribe al menos 3 letras.")]
    public string? Busqueda { get; set; }

    /// <summary>Medicamentos encontrados; nulo mientras no se busque o si la búsqueda falló.</summary>
    public List<MedicamentoModel>? Medicamentos { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // Al abrir la página sin buscar solo se muestra el formulario, sin errores.
        if (Request.Query.Count == 0)
        {
            ModelState.Clear();
            return;
        }

        if (!ModelState.IsValid)
        {
            return;
        }

        var resultado = await medicamentos.BuscarAsync(Busqueda!, cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Medicamentos = resultado.EsExito ? resultado.Datos : null;
    }

    /// <summary>"Sí", "No" o "No disponible" si Farmacia no informó la existencia.</summary>
    public static string Existencia(MedicamentoModel medicamento) => medicamento.HayExistencia switch
    {
        true => "Sí",
        false => "No",
        null => "No disponible",
    };
}
