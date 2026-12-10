using System.Net.Http.Json;
using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public static class LectorRespuestas
{
    /// <summary>Lee <c>data.attributes</c> si la API respondió con éxito, o su lista de errores.</summary>
    public static Task<ResultadoApi<T>> LeerAsync<T>(HttpResponseMessage respuesta, CancellationToken cancellationToken) =>
        LeerAsync<RespuestaApi<T>, T>(respuesta, cuerpo => cuerpo.Data.Attributes, default, cancellationToken);

    /// <summary>Lee los <c>attributes</c> de cada elemento de <c>data</c>; si la API falló, una lista vacía y sus errores.</summary>
    public static Task<ResultadoApi<List<T>>> LeerListaAsync<T>(HttpResponseMessage respuesta, CancellationToken cancellationToken) =>
        LeerAsync<RespuestaListaApi<T>, List<T>>(
            respuesta, cuerpo => cuerpo.Data.ConvertAll(recurso => recurso.Attributes), [], cancellationToken);

    private static async Task<ResultadoApi<T>> LeerAsync<TCuerpo, T>(
        HttpResponseMessage respuesta,
        Func<TCuerpo, T> extraer,
        T? siFalla,
        CancellationToken cancellationToken) =>
        respuesta.IsSuccessStatusCode
            ? new ResultadoApi<T> { Datos = extraer((await respuesta.Content.ReadFromJsonAsync<TCuerpo>(cancellationToken))!) }
            : new ResultadoApi<T>
            {
                Datos = siFalla,
                Errores = (await respuesta.Content.ReadFromJsonAsync<RespuestaErroresApi>(cancellationToken))!.Errors,
            };
}
