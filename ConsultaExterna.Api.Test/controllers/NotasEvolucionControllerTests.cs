using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class NotasEvolucionControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medica = UsuariosPrueba.MedicoNotas;
    private const string Evolucion = "Glucosa en ayuno mayor a la meta";
    private const string Ajuste = "Se aumenta la dosis de metformina";
    private const string Sin = "sin nota";

    /// <summary>
    /// CU-11 · Registrar nota de evolución. La médica de las notas tiene hoy consultas abiertas
    /// subsecuentes a las 08:00 (sin nota) y 09:30 (con nota), una abierta de primera vez a las 08:30
    /// y una cerrada a las 09:00; la consulta se indica por la hora de su cita. Los textos se guardan
    /// sin espacios a los lados. Al final se revisa la nota de la consulta: los rechazos no guardan
    /// nada.
    /// </summary>
    [Theory]
    [InlineData(Medica, "08:00", " " + Evolucion + " ", "SIN_CAMBIOS", Ajuste, HttpStatusCode.Created,
        "SIN_CAMBIOS " + Evolucion + " / " + Ajuste, "SinCambios · " + Evolucion + " · " + Ajuste)]
    [InlineData(Medica, "08:30", Evolucion, "MEJORIA", Ajuste, HttpStatusCode.BadRequest, MensajesError.ConsultaNoSubsecuente, Sin)]
    [InlineData(Medica, "09:00", Evolucion, "MEJORIA", Ajuste, HttpStatusCode.BadRequest, MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medica, "09:30", Evolucion, "EMPEORAMIENTO", Ajuste, HttpStatusCode.Conflict, MensajesError.NotaEvolucionDuplicada,
        "Mejoria · Glucosa estable · Sin ajuste")]
    [InlineData(Medica, ClavesConsulta.DeOtroMedico, Evolucion, "MEJORIA", Ajuste, HttpStatusCode.BadRequest,
        MensajesError.ConsultaDeOtroMedico, Sin)]
    [InlineData(Medica, ClavesConsulta.Inexistente, Evolucion, "MEJORIA", Ajuste, HttpStatusCode.NotFound, MensajesError.ConsultaNoEncontrada, Sin)]
    [InlineData(Medica, "08:30", Evolucion, "REGULAR", Ajuste, HttpStatusCode.BadRequest,
        "El campo respuestaTratamiento no tiene un valor permitido.", Sin)]
    [InlineData(Medica, "08:30", Evolucion, "MEJORIA", "", HttpStatusCode.BadRequest, "El campo ajusteTratamiento es obligatorio.", Sin)]
    [InlineData(UsuariosPrueba.RecepcionNotas, "08:00", Evolucion, "MEJORIA", Ajuste, HttpStatusCode.Forbidden, MensajesError.SinPermiso, Sin)]
    public async Task RegistrarNotaEvolucion(
        string usuario,
        string consulta,
        string evolucion,
        string respuestaTratamiento,
        string ajusteTratamiento,
        HttpStatusCode codigo,
        string resultado,
        string guardada)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicaNotas, consulta);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(
            Rutas.NotaEvolucion(claveConsulta), new { evolucion, respuestaTratamiento, ajusteTratamiento });

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json, claveConsulta));
        Assert.Equal(guardada, await ConsultasPrueba.NotaEvolucionAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Registrar la nota de evolución no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task NotaEvolucion_SinToken_Regresa401(string claveConsulta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.PostJsonAsync(Rutas.NotaEvolucion(Guid.Parse(claveConsulta)), new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"RESPUESTA evolución / ajuste" de la nota, si es de la consulta pedida, o los errores.</summary>
    private static string Resumir(JsonDocument json, Guid claveConsulta)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var nota = ApiCliente.Atributos(json);
        Assert.Equal(claveConsulta, nota.GetProperty("claveConsulta").GetGuid());
        Assert.NotEqual(Guid.Empty, nota.GetProperty("clave").GetGuid());
        return $"{nota.GetProperty("respuestaTratamiento").GetString()} {nota.GetProperty("evolucion").GetString()} / " +
            nota.GetProperty("ajusteTratamiento").GetString();
    }
}
