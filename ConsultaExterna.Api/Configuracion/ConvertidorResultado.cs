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

    /// <summary>Un recurso: <c>{ "data": { "type", "attributes" } }</c>, con 200 o el código de éxito indicado.</summary>
    public static IActionResult ARespuesta<T>(
        this Resultado<T> resultado,
        string tipo,
        int codigoExito = StatusCodes.Status200OK) =>
        Convertir(resultado, valor => new Respuesta<T>(new Recurso<T>(tipo, valor)), codigoExito);

    /// <summary>Una lista: <c>{ "data": [ { "type", "attributes" } ] }</c>.</summary>
    public static IActionResult ARespuestaLista<T>(this Resultado<List<T>> resultado, string tipo) =>
        Convertir(resultado, valores => Lista(tipo, valores), StatusCodes.Status200OK);

    private static RespuestaLista<T> Lista<T>(string tipo, List<T> valores) =>
        new(valores.ConvertAll(valor => new Recurso<T>(tipo, valor)));

    private static ObjectResult Convertir<T>(Resultado<T> resultado, Func<T, object> cuerpo, int codigoExito) =>
        resultado.EsExito
            ? new ObjectResult(cuerpo(resultado.Valor!)) { StatusCode = codigoExito }
            : new ObjectResult(new RespuestaErrores(resultado.Errores)) { StatusCode = CodigosHttp[resultado.Falla!.Value] };
}
