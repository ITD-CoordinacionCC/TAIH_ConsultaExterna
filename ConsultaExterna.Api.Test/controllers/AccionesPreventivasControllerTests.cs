using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class AccionesPreventivasControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medica = UsuariosPrueba.MedicoPreventivas;
    private const string Orientacion = RegistrarAccionPreventivaRequest.Orientacion;
    private const string Deteccion = RegistrarAccionPreventivaRequest.Deteccion;
    private const string Plan = "Plan de alimentación y actividad física";
    private const string Glucosa = "Glucosa capilar";
    private const string Sin = "sin acciones";

    /// <summary>
    /// CU-12 · Registrar acción preventiva. La médica de las acciones preventivas tiene hoy consultas
    /// abiertas a las 08:00, 08:30 y 09:30 y una cerrada a las 09:00; la consulta se indica por la
    /// hora de su cita. Cada éxito usa su propia consulta, y en la de las 08:30 solo hay rechazos. Los
    /// textos se guardan sin espacios a los lados, y fuera de la detección el resultado no se guarda.
    /// Al final se revisan las acciones de la consulta: los rechazos no guardan nada.
    /// </summary>
    [Theory]
    [InlineData(Medica, "08:00", Orientacion, " " + Plan + " ", "No aplica", HttpStatusCode.Created,
        "ORIENTACION " + Plan + " / -", "Orientacion · " + Plan + " · -")]
    [InlineData(Medica, "09:30", Deteccion, Glucosa, " 98 mg/dL ", HttpStatusCode.Created,
        "DETECCION " + Glucosa + " / 98 mg/dL", "Deteccion · " + Glucosa + " · 98 mg/dL")]
    [InlineData(Medica, "08:30", Deteccion, Glucosa, " ", HttpStatusCode.BadRequest, MensajesError.DeteccionSinResultado, Sin)]
    [InlineData(Medica, "08:30", Orientacion, "", null, HttpStatusCode.BadRequest, "El campo descripcion es obligatorio.", Sin)]
    [InlineData(Medica, "08:30", "CIRUGIA", Plan, null, HttpStatusCode.BadRequest, "El campo tipo no tiene un valor permitido.", Sin)]
    [InlineData(Medica, "09:00", Orientacion, Plan, null, HttpStatusCode.BadRequest, MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medica, ClavesConsulta.DeOtroMedico, Orientacion, Plan, null, HttpStatusCode.BadRequest,
        MensajesError.ConsultaDeOtroMedico, Sin)]
    [InlineData(Medica, ClavesConsulta.Inexistente, Orientacion, Plan, null, HttpStatusCode.NotFound, MensajesError.ConsultaNoEncontrada, Sin)]
    [InlineData(UsuariosPrueba.RecepcionPreventivas, "08:30", Orientacion, Plan, null, HttpStatusCode.Forbidden, MensajesError.SinPermiso, Sin)]
    public async Task RegistrarAccionPreventiva(
        string usuario,
        string consulta,
        string tipo,
        string descripcion,
        string? resultado,
        HttpStatusCode codigo,
        string respuestaEsperada,
        string guardadas)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicaPreventivas, consulta);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.AccionesPreventivas(claveConsulta), new { tipo, descripcion, resultado });

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(respuestaEsperada, Resumir(json, claveConsulta));
        Assert.Equal(guardadas, await ConsultasPrueba.AccionesPreventivasAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Registrar acciones preventivas no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task AccionPreventiva_SinToken_Regresa401(string claveConsulta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.PostJsonAsync(Rutas.AccionesPreventivas(Guid.Parse(claveConsulta)), new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"TIPO descripción / resultado" de la acción ("-" sin resultado), si es de la consulta pedida, o los errores.</summary>
    private static string Resumir(JsonDocument json, Guid claveConsulta)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var accion = ApiCliente.Atributos(json);
        Assert.Equal(claveConsulta, accion.GetProperty("claveConsulta").GetGuid());
        Assert.NotEqual(Guid.Empty, accion.GetProperty("clave").GetGuid());
        return $"{accion.GetProperty("tipo").GetString()} {accion.GetProperty("descripcion").GetString()} / " +
            (accion.GetProperty("resultado").GetString() ?? "-");
    }
}
