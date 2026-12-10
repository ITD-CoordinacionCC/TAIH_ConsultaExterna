using System.Net.Http.Json;
using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public static class LectorRespuestas
{
    /// <summary>Lee <c>data.attributes</c> si la API respondió con éxito, o su lista de errores.</summary>
    public static async Task<ResultadoApi<T>> LeerAsync<T>(HttpResponseMessage respuesta, CancellationToken cancellationToken) =>
        respuesta.IsSuccessStatusCode
            ? new ResultadoApi<T>
            {
                Datos = (await respuesta.Content.ReadFromJsonAsync<RespuestaApi<T>>(cancellationToken))!.Data.Attributes,
            }
            : new ResultadoApi<T>
            {
                Errores = (await respuesta.Content.ReadFromJsonAsync<RespuestaErroresApi>(cancellationToken))!.Errors,
            };
}
