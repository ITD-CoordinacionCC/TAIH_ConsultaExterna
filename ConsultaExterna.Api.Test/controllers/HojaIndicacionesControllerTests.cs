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
    private const string SinEstudios = " · sin estudios";
    private const string Pendientes = " · sin referencias";

    /// <summary>
    /// CU-20 · Consultar hoja de indicaciones. La consulta se indica por la hora de su cita de hoy con
    /// la médica de la hoja (<see cref="HojaPrueba"/>), o no existe. Cualquier médico consulta la hoja
    /// de una consulta cerrada, resumida como "paciente · médico · especialidad · inicio (UTC) ·
    /// diagnósticos · plan · seguimiento · receta · estudios · referencias", con la receta como "folio
    /// folioFarmacia ESTADO", cada estudio como "TIPO región PRIORIDAD folio" y cada referencia como
    /// "DESTINO motivo PRIORIDAD folio". Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Medica, H.Completa, HttpStatusCode.OK,
        Encabezado + "I10 PRINCIPAL, E11.9 SECUNDARIO · " + H.PlanCompleta + " · " + H.Seguimiento + " · " +
        RecetaPrueba.FolioHoja + " " + RecetaPrueba.FolioFarmaciaSembrado + " LISTA_PARA_RECOGER · " +
        "ULTRASONIDO Abdomen superior ORDINARIA " + EstudioPrueba.FolioSembrado + "; RADIOGRAFIA Tórax PREFERENTE " + EstudioPrueba.FolioRadiografia +
        " · QUIROFANO " + ReferenciaPrueba.MotivoSembrado + " PREFERENTE " + ReferenciaPrueba.FolioDestinoSembrado)]
    [InlineData(UsuariosPrueba.MedicoCierre, H.SinSeguimiento, HttpStatusCode.OK,
        Encabezado + "E11.9 PRINCIPAL · " + H.PlanSinSeguimiento + " · sin seguimiento · sin receta" + SinEstudios + Pendientes)]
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

    /// <summary>"DESTINO motivo PRIORIDAD folio" de cada referencia, separadas por "; ", o "sin referencias".</summary>
    private static string ResumirReferencias(JsonElement referencias) => referencias.GetArrayLength() == 0
        ? "sin referencias"
        : string.Join("; ", referencias.EnumerateArray().Select(referencia =>
            $"{referencia.GetProperty("servicioDestino").GetString()} {referencia.GetProperty("motivo").GetString()} " +
            $"{referencia.GetProperty("prioridad").GetString()} {referencia.GetProperty("folioDestino").GetString()}"));

    /// <summary>"TIPO región PRIORIDAD folio" de cada estudio, separados por "; ", o "sin estudios". Revisa que cada uno traiga su clave.</summary>
    public static string ResumirEstudios(JsonElement estudios) => estudios.GetArrayLength() == 0
        ? "sin estudios"
        : string.Join("; ", estudios.EnumerateArray().Select(estudio =>
        {
            Assert.NotEqual(Guid.Empty, estudio.GetProperty("clave").GetGuid());
            return $"{estudio.GetProperty("tipoEstudio").GetString()} {estudio.GetProperty("regionAnatomica").GetString()} " +
                $"{estudio.GetProperty("prioridad").GetString()} {estudio.GetProperty("folioImagenologia").GetString()}";
        }));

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
            ResumirEstudios(hoja.GetProperty("estudiosSolicitados")),
            ResumirReferencias(hoja.GetProperty("referencias")));
    }
}
