using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using F = ConsultaExterna.Api.Test.Helpers.ReferenciasFalso;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class ProcedimientosQuirurgicosControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoProcedimientos;

    /// <summary>
    /// CU-18 · Catálogo de procedimientos de Quirófano, para referir a Quirófano. Se le pregunta a Quirófano
    /// cada vez (<see cref="QuirofanoFalso"/>); la falla indica cómo responde su catálogo (vacía si
    /// responde), y cualquier falla es un 503. Solo los médicos lo consultan.
    /// </summary>
    [Theory]
    [InlineData(Medico, "", HttpStatusCode.OK, "PRC-001 Apendicectomía; PRC-002 Colecistectomía laparoscópica")]
    [InlineData(Medico, F.FallaConError, HttpStatusCode.ServiceUnavailable, MensajesError.QuirofanoNoDisponible)]
    [InlineData(Medico, F.FallaSinConexion, HttpStatusCode.ServiceUnavailable, MensajesError.QuirofanoNoDisponible)]
    [InlineData(Medico, F.FallaLenta, HttpStatusCode.ServiceUnavailable, MensajesError.QuirofanoNoDisponible)]
    [InlineData(Medico, F.FallaInvalida, HttpStatusCode.ServiceUnavailable, MensajesError.QuirofanoNoDisponible)]
    [InlineData(Medico, F.FallaNula, HttpStatusCode.ServiceUnavailable, MensajesError.QuirofanoNoDisponible)]
    [InlineData(UsuariosPrueba.RecepcionProcedimientos, "", HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ListarProcedimientosQuirurgicos(string usuario, string falla, HttpStatusCode codigo, string resultado)
    {
        fabrica.CatalogoQuirofano.Falla = falla;
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.ProcedimientosQuirurgicos);

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json));
    }

    [Theory]
    [InlineData(Rutas.ProcedimientosQuirurgicos)]
    public async Task ListarProcedimientosQuirurgicos_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"clave nombre" de cada procedimiento unidos con "; ", o los errores.</summary>
    private static string Resumir(System.Text.Json.JsonDocument json) =>
        json.RootElement.TryGetProperty("errors", out var errores)
            ? string.Join("; ", errores.EnumerateArray().Select(error => error.GetString()))
            : string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray().Select(recurso =>
            {
                Assert.Equal(TiposRecurso.ProcedimientoQuirurgico, recurso.GetProperty("type").GetString());
                var procedimiento = recurso.GetProperty("attributes");
                return $"{procedimiento.GetProperty("claveProcedimiento").GetString()} {procedimiento.GetProperty("nombre").GetString()}";
            }));
}
