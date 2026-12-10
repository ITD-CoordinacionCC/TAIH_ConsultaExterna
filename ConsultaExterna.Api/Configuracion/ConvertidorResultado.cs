using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Configuracion;

/// <summary>Único lugar donde un <see cref="Resultado{T}"/> se convierte en respuesta HTTP.</summary>
public static class ConvertidorResultado
{
    private static readonly Dictionary<TipoFalla, int> CodigosHttp = new()
    {
        [TipoFalla.Validacion] = StatusCodes.Status400BadRequest,
        [TipoFalla.NoAutenticado] = StatusCodes.Status401Unauthorized,
        [TipoFalla.NoEncontrado] = StatusCodes.Status404NotFound,
        [TipoFalla.Duplicado] = StatusCodes.Status409Conflict,
        [TipoFalla.ServicioExterno] = StatusCodes.Status503ServiceUnavailable,
    };

    public static IActionResult ARespuesta<T>(this Resultado<T> resultado, string tipo) =>
        resultado.EsExito
            ? new OkObjectResult(new Respuesta<T>(new Recurso<T>(tipo, resultado.Valor!)))
            : new ObjectResult(new RespuestaErrores(resultado.Errores)) { StatusCode = CodigosHttp[resultado.Falla!.Value] };
}
