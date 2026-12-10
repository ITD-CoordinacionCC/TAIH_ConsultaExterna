using System.Globalization;
using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/indicadores-oportunidad</c>.</summary>
public sealed class IndicadoresService(HttpClient http) : IIndicadoresService
{
    private const string FormatoFecha = "yyyy-MM-dd";

    public async Task<ResultadoApi<List<IndicadoresEspecialidadModel>>> ConsultarAsync(
        DateOnly desde,
        DateOnly hasta,
        Guid? claveEspecialidad,
        CancellationToken cancellationToken)
    {
        // AddQueryString omite los valores nulos: sin especialidad, la API regresa todas.
        var ruta = QueryHelpers.AddQueryString(RutasApi.Indicadores, new Dictionary<string, string?>
        {
            ["desde"] = desde.ToString(FormatoFecha, CultureInfo.InvariantCulture),
            ["hasta"] = hasta.ToString(FormatoFecha, CultureInfo.InvariantCulture),
            ["claveEspecialidad"] = claveEspecialidad?.ToString(),
        });
        using var respuesta = await http.GetAsync(ruta, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<IndicadoresEspecialidadModel>(respuesta, cancellationToken);
    }
}
