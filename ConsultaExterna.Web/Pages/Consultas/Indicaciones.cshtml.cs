using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-20 · Consultar hoja de indicaciones. Se abre desde una cita atendida de la agenda o desde una
/// consulta cerrada del historial; muestra la hoja para entregarla impresa al paciente y su familia,
/// con las fechas en hora local. La API revisa que la consulta exista y esté cerrada.
/// </summary>
public sealed class IndicacionesModel(IConsultasService consultas, RelojHospital reloj) : PageModel
{
    public const string SinSeguimiento = "Sin fecha sugerida.";
    public const string SinReceta = "Sin receta en esta consulta.";
    public const string SinEstudios = "Sin estudios solicitados.";
    public const string SinReferencias = "Sin referencias a otros servicios.";

    /// <summary>Una referencia: <c>{0}</c> es el destino, <c>{1}</c> la prioridad, <c>{2}</c> el motivo y <c>{3}</c> el folio del destino.</summary>
    public const string Referencia = "{0} ({1}): {2}, folio {3}";
    private const string FormatoFecha = "dd/MM/yyyy";

    [BindProperty(SupportsGet = true)]
    public Guid ClaveConsulta { get; set; }

    /// <summary>La hoja; nula si la API la rechazó, y su error se muestra.</summary>
    public HojaIndicacionesModel? Hoja { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var resultado = await consultas.ConsultarHojaIndicacionesAsync(ClaveConsulta, cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Hoja = resultado.Datos;
    }

    /// <summary>Fecha y hora local de la consulta.</summary>
    public string Fecha(HojaIndicacionesModel hoja) =>
        reloj.ALocal(hoja.InicioEn.UtcDateTime).ToString(FormatoFecha + " HH:mm", CultureInfo.InvariantCulture);

    public static string Receta(HojaIndicacionesModel hoja) =>
        hoja.Receta is { } receta ? TextoReceta.De(receta) : SinReceta;

    /// <summary>Cada referencia como "Destino (prioridad): motivo, folio X", separadas por "; ", o <see cref="SinReferencias"/>.</summary>
    public static string Referencias(HojaIndicacionesModel hoja) => hoja.Referencias.Count == 0
        ? SinReferencias
        : string.Join("; ", hoja.Referencias.Select(referencia => string.Format(
            CultureInfo.InvariantCulture,
            Referencia,
            EntradaReferencia.Destinos[referencia.ServicioDestino],
            EntradaReferencia.Prioridades[referencia.Prioridad].ToLowerInvariant(),
            referencia.Motivo,
            referencia.FolioDestino)));

    public static string Seguimiento(HojaIndicacionesModel hoja) =>
        hoja.FechaSeguimiento?.ToString(FormatoFecha, CultureInfo.InvariantCulture) ?? SinSeguimiento;
}
