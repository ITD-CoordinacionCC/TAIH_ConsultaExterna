using ConsultaExterna.Api.Domain.dtos.responses;

namespace ConsultaExterna.Api.Configuracion;

/// <summary>Escribe <c>{ "errors": [ "..." ] }</c> desde el middleware (401, 403, 429 y 500).</summary>
public static class EscritorErrores
{
    public static Task EscribirAsync(HttpResponse respuesta, int codigo, string mensaje)
    {
        respuesta.StatusCode = codigo;
        return respuesta.WriteAsJsonAsync(new RespuestaErrores([mensaje]));
    }
}
