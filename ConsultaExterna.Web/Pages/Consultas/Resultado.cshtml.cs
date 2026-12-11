using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-15 · Consultar resultado de estudio. Se abre desde la hoja de indicaciones o el historial;
/// muestra el estado del estudio en Imagenología y, si ya está interpretado, su informe, con las
/// fechas en hora local. La API revisa que el estudio exista y que Imagenología responda.
/// </summary>
public sealed class ResultadoModel(IEstudiosService estudios, RelojHospital reloj) : PageModel
{
    public const string SinFecha = "Sin fecha.";
    public const string InformePendiente = "El informe aún no está disponible.";
    private const string FormatoFecha = "dd/MM/yyyy HH:mm";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveEstudio { get; set; }

    /// <summary>El resultado; nulo si la API lo rechazó, y su error se muestra.</summary>
    public ResultadoEstudioModel? Resultado { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var resultado = await estudios.ConsultarResultadoAsync(ClaveEstudio, cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Resultado = resultado.Datos;
    }

    public static string Estudio(ResultadoEstudioModel resultado) =>
        TextoEstudio.De(resultado.TipoEstudio, resultado.RegionAnatomica, resultado.Prioridad, resultado.FolioImagenologia);

    public static string Estado(ResultadoEstudioModel resultado) =>
        TextoEstudio.Estados.GetValueOrDefault(resultado.Estado, resultado.Estado);

    /// <summary>Fecha y hora local, o <see cref="SinFecha"/>.</summary>
    public string Fecha(DateTimeOffset? fecha) =>
        fecha is { } valor ? reloj.ALocal(valor.UtcDateTime).ToString(FormatoFecha, CultureInfo.InvariantCulture) : SinFecha;
}
