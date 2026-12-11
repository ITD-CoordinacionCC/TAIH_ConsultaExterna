using System.Globalization;
using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using I = ConsultaExterna.Api.Test.Helpers.ImagenologiaFalso;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class ResultadoEstudioControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoEstudio;
    private const string Torax = "RADIOGRAFIA Tórax ORDINARIA ";
    private const string Inexistente = "";

    /// <summary>
    /// CU-15 · Consultar resultado de estudio. El estudio se indica por su folio de Imagenología: los
    /// de la consulta de los resultados (<see cref="EstudioPrueba"/>), cada uno con la respuesta que
    /// simula <see cref="ImagenologiaFalso"/>, o uno que no existe. Cualquier médico lo consulta. Se
    /// resume como "TIPO región PRIORIDAD folio · ESTADO · programado · realizado · informe", con las
    /// fechas en UTC y el informe como "hallazgos / conclusión / interpretación".
    /// Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Medico, I.FolioInterpretado, HttpStatusCode.OK,
        "TOMOGRAFIA Cráneo PREFERENTE " + I.FolioInterpretado + " · INTERPRETADA · 2026-12-10T13:00:00Z · 2026-12-10T13:20:00Z · " +
        I.Hallazgos + " / " + I.Conclusion + " / 2026-12-10T14:00:00Z")]
    [InlineData(UsuariosPrueba.MedicoReceta, I.FolioProgramado, HttpStatusCode.OK,
        Torax + I.FolioProgramado + " · PROGRAMADA · 2026-12-10T13:00:00Z · sin realizar · sin informe")]
    [InlineData(Medico, I.FolioRechazado, HttpStatusCode.OK,
        Torax + I.FolioRechazado + " · RECHAZADA · sin programar · sin realizar · sin informe")]
    [InlineData(Medico, I.FolioPerdido, HttpStatusCode.ServiceUnavailable, MensajesError.ImagenologiaNoDisponible)]
    [InlineData(Medico, I.FallaConError, HttpStatusCode.ServiceUnavailable, MensajesError.ImagenologiaNoDisponible)]
    [InlineData(Medico, I.FallaSinConexion, HttpStatusCode.ServiceUnavailable, MensajesError.ImagenologiaNoDisponible)]
    [InlineData(Medico, I.FallaLenta, HttpStatusCode.ServiceUnavailable, MensajesError.ImagenologiaNoDisponible)]
    [InlineData(Medico, I.FallaInvalida, HttpStatusCode.ServiceUnavailable, MensajesError.ImagenologiaNoDisponible)]
    [InlineData(Medico, I.FallaNula, HttpStatusCode.ServiceUnavailable, MensajesError.ImagenologiaNoDisponible)]
    [InlineData(Medico, Inexistente, HttpStatusCode.NotFound, MensajesError.EstudioNoEncontrado)]
    [InlineData(UsuariosPrueba.RecepcionEstudio, I.FolioInterpretado, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ConsultarResultadoEstudio(string usuario, string folio, HttpStatusCode codigo, string resultado)
    {
        var claveEstudio = await ConsultasPrueba.ClaveEstudioAsync(fabrica.CadenaConexion, folio);
        var antes = await ConsultasPrueba.UltimoFolioEstudioAsync(fabrica.CadenaConexion, claveEstudio);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.ResultadoEstudio(claveEstudio));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json, claveEstudio));
        Assert.Equal(antes, await ConsultasPrueba.UltimoFolioEstudioAsync(fabrica.CadenaConexion, claveEstudio));
    }

    /// <summary>Consultar resultados de estudios no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task ConsultarResultadoEstudio_SinToken_Regresa401(string claveEstudio)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.GetAsync(Rutas.ResultadoEstudio(Guid.Parse(claveEstudio)));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>El resultado resumido, si es el del estudio pedido, o los errores.</summary>
    private static string Resumir(JsonDocument json, Guid claveEstudio)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        Assert.Equal(TiposRecurso.ResultadoEstudio, json.RootElement.GetProperty("data").GetProperty("type").GetString());
        var estudio = ApiCliente.Atributos(json);
        Assert.Equal(claveEstudio, estudio.GetProperty("clave").GetGuid());
        var programacion = estudio.GetProperty("fechaProgramada");
        var realizacion = estudio.GetProperty("fechaRealizacion");
        var informe = estudio.GetProperty("informe");
        return string.Join(" · ",
            $"{estudio.GetProperty("tipoEstudio").GetString()} {estudio.GetProperty("regionAnatomica").GetString()} " +
            $"{estudio.GetProperty("prioridad").GetString()} {estudio.GetProperty("folioImagenologia").GetString()}",
            estudio.GetProperty("estado").GetString(),
            programacion.ValueKind == JsonValueKind.Null ? "sin programar" : Utc(programacion),
            realizacion.ValueKind == JsonValueKind.Null ? "sin realizar" : Utc(realizacion),
            informe.ValueKind == JsonValueKind.Null
                ? "sin informe"
                : $"{informe.GetProperty("hallazgos").GetString()} / {informe.GetProperty("conclusion").GetString()} / " +
                  Utc(informe.GetProperty("fechaInterpretacion")));
    }

    private static string Utc(JsonElement fecha) =>
        fecha.GetDateTimeOffset().UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
}
