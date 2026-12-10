using System.Globalization;
using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class IndicadoresControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Jefe = UsuariosPrueba.JefeIndicadores;
    private const string Pediatria = "Pediatría";
    private const string PediatriaSemana = Pediatria + " 20.0 3.5 2 1";
    private const string TraumaSemana = "Traumatología y Ortopedia 7.0 15.5 1 1";
    private const string Inexistente = "Especialidad inexistente";

    /// <summary>
    /// CU-21 · Consultar indicadores de oportunidad, sobre las citas de noviembre de
    /// <see cref="IndicadoresPrueba"/>. Cada especialidad se resume como "especialidad espera
    /// promedio (minutos) días promedio de anticipación atendidas canceladas", en orden alfabético; un
    /// promedio sin datos es "-". La especialidad se indica por su nombre (vacío: sin filtro). Es una
    /// consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Jefe, "2026-11-01", "2026-11-07", "", HttpStatusCode.OK, PediatriaSemana + "; " + TraumaSemana)]
    [InlineData(Jefe, "2026-11-01", "2026-11-07", Pediatria, HttpStatusCode.OK, PediatriaSemana)]
    [InlineData(Jefe, "2026-11-05", "2026-11-05", "", HttpStatusCode.OK, TraumaSemana)]
    [InlineData(Jefe, "2026-11-01", "2026-12-01", Pediatria, HttpStatusCode.OK, Pediatria + " 16.7 3.0 3 1")]
    [InlineData(Jefe, "2026-11-06", "2026-11-09", "", HttpStatusCode.OK, "Traumatología y Ortopedia - 2.0 0 0")]
    [InlineData(Jefe, "2026-11-11", "2026-11-30", "", HttpStatusCode.OK, "")]
    [InlineData(Jefe, "2026-11-01", "2026-11-07", Inexistente, HttpStatusCode.OK, "")]
    [InlineData(Jefe, "2026-11-01", "2026-12-02", "", HttpStatusCode.BadRequest, MensajesError.RangoExcedido)]
    [InlineData(Jefe, "2026-11-07", "2026-11-01", "", HttpStatusCode.BadRequest, MensajesError.RangoInvertido)]
    [InlineData(Jefe, null, "2026-11-07", "", HttpStatusCode.BadRequest, "El campo desde es obligatorio.")]
    [InlineData(Jefe, "2026-11-01", null, "", HttpStatusCode.BadRequest, "El campo hasta es obligatorio.")]
    [InlineData(Jefe, "primero", "2026-11-07", "", HttpStatusCode.BadRequest, "El campo desde no tiene un valor válido.")]
    [InlineData(UsuariosPrueba.RecepcionIndicadores, "2026-11-01", "2026-11-07", "", HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ConsultarIndicadores(string usuario, string? desde, string? hasta, string especialidad, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);
        var especialidades = await cliente.CatalogoAsync(Rutas.Especialidades);
        var antes = await ConsultasPrueba.ContarCitasAsync(fabrica.CadenaConexion, IndicadoresPrueba.Pediatria);

        using var respuesta = await cliente.GetAsync(Ruta(desde, hasta, Clave(especialidades, especialidad)));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json, especialidades));
        Assert.Equal(antes, await ConsultasPrueba.ContarCitasAsync(fabrica.CadenaConexion, IndicadoresPrueba.Pediatria));
    }

    [Theory]
    [InlineData(Rutas.Indicadores)]
    public async Task ConsultarIndicadores_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>La clave de la especialidad del catálogo, una clave que no existe, o nula sin filtro.</summary>
    private static string? Clave(Dictionary<string, Guid> especialidades, string especialidad) => especialidad switch
    {
        "" => null,
        Inexistente => Guid.Empty.ToString(),
        _ => especialidades[especialidad].ToString(),
    };

    private static string Ruta(string? desde, string? hasta, string? claveEspecialidad)
    {
        var parametros = new Dictionary<string, string?> { ["desde"] = desde, ["hasta"] = hasta, ["claveEspecialidad"] = claveEspecialidad }
            .Where(parametro => parametro.Value is not null);
        return QueryHelpers.AddQueryString(Rutas.Indicadores, parametros);
    }

    private static string Resumir(JsonDocument json, Dictionary<string, Guid> especialidades)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        return string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray().Select(recurso =>
        {
            Assert.Equal(TiposRecurso.IndicadoresOportunidad, recurso.GetProperty("type").GetString());
            var indicadores = recurso.GetProperty("attributes");
            var nombre = indicadores.GetProperty("especialidad").GetString()!;
            Assert.Equal(especialidades[nombre], indicadores.GetProperty("claveEspecialidad").GetGuid());
            return $"{nombre} {Promedio(indicadores.GetProperty("esperaPromedioMinutos"))} " +
                $"{Promedio(indicadores.GetProperty("diasPromedioAgenda"))} " +
                $"{indicadores.GetProperty("citasAtendidas").GetInt32()} {indicadores.GetProperty("citasCanceladas").GetInt32()}";
        }));
    }

    private static string Promedio(JsonElement valor) =>
        valor.ValueKind == JsonValueKind.Null ? "-" : valor.GetDecimal().ToString("0.0", CultureInfo.InvariantCulture);
}
