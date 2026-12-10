using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class Cie10ControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    /// <summary>
    /// El catálogo CIE-10 reducido que carga el script, en orden de código; es solo de los médicos.
    /// Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.MedicoDiagnosticos, HttpStatusCode.OK,
        "43 códigos: A09 Diarrea y gastroenteritis de presunto origen infeccioso … Z34.9 Supervisión de embarazo normal, no especificado")]
    [InlineData(UsuariosPrueba.RecepcionDiagnosticos, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ListarCie10(string usuario, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.Cie10);

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json));
    }

    [Theory]
    [InlineData(Rutas.Cie10)]
    public async Task ListarCie10_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"N códigos: primero … último" del catálogo, o los errores.</summary>
    private static string Resumir(System.Text.Json.JsonDocument json)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var recursos = json.RootElement.GetProperty("data").EnumerateArray().ToList();
        Assert.All(recursos, recurso => Assert.Equal(TiposRecurso.Cie10, recurso.GetProperty("type").GetString()));
        var codigos = recursos
            .Select(recurso => recurso.GetProperty("attributes"))
            .Select(codigo => $"{codigo.GetProperty("codigo").GetString()} {codigo.GetProperty("descripcion").GetString()}")
            .ToList();
        return $"{codigos.Count} códigos: {codigos[0]} … {codigos[^1]}";
    }
}
