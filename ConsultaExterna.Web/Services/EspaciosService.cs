using System.Globalization;
using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/espacios</c>.</summary>
public sealed class EspaciosService(HttpClient http) : IEspaciosService
{
    public async Task<ResultadoApi<List<EspacioDisponibleModel>>> ConsultarDisponibilidadAsync(
        Guid claveEspecialidad,
        DateOnly fecha,
        Guid? claveMedico,
        CancellationToken cancellationToken)
    {
        // AddQueryString omite los valores nulos: sin médico, la API regresa los de todos.
        var ruta = QueryHelpers.AddQueryString(RutasApi.Espacios, new Dictionary<string, string?>
        {
            ["claveEspecialidad"] = claveEspecialidad.ToString(),
            ["fecha"] = fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["claveMedico"] = claveMedico?.ToString(),
        });
        using var respuesta = await http.GetAsync(ruta, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<EspacioDisponibleModel>(respuesta, cancellationToken);
    }
}
