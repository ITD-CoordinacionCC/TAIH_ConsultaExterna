using System.Globalization;
using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using H = ConsultaExterna.Api.Test.BaseDatos.HojaPrueba;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class HojaIndicacionesControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medica = UsuariosPrueba.MedicoHoja;
    private const string Encabezado = H.Paciente + " · " + UsuariosPrueba.MedicaDeLaHoja + " · Cardiología · 2026-12-10T14:55:00Z · ";
    private const string Pendientes = " · 0 estudios · 0 referencias";

    /// <summary>
    /// CU-20 · Consultar hoja de indicaciones. La consulta se indica por la hora de su cita de hoy con
    /// la médica de la hoja (<see cref="HojaPrueba"/>), o no existe. Cualquier médico consulta la hoja
    /// de una consulta cerrada, resumida como "paciente · médico · especialidad · inicio (UTC) ·
    /// diagnósticos · plan · seguimiento · receta · estudios · referencias", con la receta como "folio
    /// folioFarmacia ESTADO"; los estudios y las referencias llegan vacíos hasta que existan los CU-14
    /// y CU-18. Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Medica, H.Completa, HttpStatusCode.OK,
        Encabezado + "I10 PRINCIPAL, E11.9 SECUNDARIO · " + H.PlanCompleta + " · " + H.Seguimiento + " · " +
        RecetaPrueba.FolioHoja + " " + RecetaPrueba.FolioFarmaciaSembrado + " LISTA_PARA_RECOGER" + Pendientes)]
    [InlineData(UsuariosPrueba.MedicoCierre, H.SinSeguimiento, HttpStatusCode.OK,
        Encabezado + "E11.9 PRINCIPAL · " + H.PlanSinSeguimiento + " · sin seguimiento · sin receta" + Pendientes)]
    [InlineData(Medica, H.Abierta, HttpStatusCode.BadRequest, MensajesError.ConsultaSinCerrar)]
    [InlineData(Medica, ClavesConsulta.Inexistente, HttpStatusCode.NotFound, MensajesError.ConsultaNoEncontrada)]
    [InlineData(UsuariosPrueba.RecepcionHoja, H.Completa, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ConsultarHojaIndicaciones(string usuario, string consulta, HttpStatusCode codigo, string resultado)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicaDeLaHoja, consulta);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.HojaIndicaciones(claveConsulta));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json, claveConsulta));
    }

    /// <summary>La hoja de indicaciones no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task HojaIndicaciones_SinToken_Regresa401(string claveConsulta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.GetAsync(Rutas.HojaIndicaciones(Guid.Parse(claveConsulta)));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"folio folioFarmacia ESTADO" de la receta, o "sin receta".</summary>
    public static string ResumirReceta(JsonElement receta) => receta.ValueKind == JsonValueKind.Null
        ? "sin receta"
        : $"{receta.GetProperty("folio").GetString()} {receta.GetProperty("folioFarmacia").GetString()} {receta.GetProperty("estado").GetString()}";

    /// <summary>La hoja resumida, si es la de la consulta pedida, o los errores.</summary>
    private static string Resumir(JsonDocument json, Guid claveConsulta)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        Assert.Equal(TiposRecurso.HojaIndicaciones, json.RootElement.GetProperty("data").GetProperty("type").GetString());
        var hoja = ApiCliente.Atributos(json);
        Assert.Equal(claveConsulta, hoja.GetProperty("clave").GetGuid());
        var diagnosticos = hoja.GetProperty("diagnosticos").EnumerateArray()
            .Select(diagnostico => $"{diagnostico.GetProperty("codigoCie10").GetString()} {diagnostico.GetProperty("tipo").GetString()}");
        var seguimiento = hoja.GetProperty("fechaSeguimiento");
        return string.Join(" · ",
            hoja.GetProperty("nombrePaciente").GetString(),
            hoja.GetProperty("nombreMedico").GetString(),
            hoja.GetProperty("especialidad").GetString(),
            hoja.GetProperty("inicioEn").GetDateTimeOffset().UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
            string.Join(", ", diagnosticos),
            hoja.GetProperty("planManejo").GetString(),
            seguimiento.ValueKind == JsonValueKind.Null ? "sin seguimiento" : seguimiento.GetString(),
            ResumirReceta(hoja.GetProperty("receta")),
            $"{hoja.GetProperty("estudiosSolicitados").GetArrayLength()} estudios",
            $"{hoja.GetProperty("referencias").GetArrayLength()} referencias");
    }
}
