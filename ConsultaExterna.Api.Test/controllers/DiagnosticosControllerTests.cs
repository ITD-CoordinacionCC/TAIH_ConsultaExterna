using System.Globalization;
using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class DiagnosticosControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoDiagnosticos;
    private const string ConPrincipal = "E11.9 · Principal · Definitivo · -";
    private const string Sin = "sin diagnósticos";

    /// <summary>La consulta abierta de la médica de la agenda: es de otro médico.</summary>
    public const string DeOtroMedico = "otra";

    /// <summary>Una consulta que no existe.</summary>
    public const string Inexistente = "";

    /// <summary>
    /// CU-10 · Registrar diagnóstico. El médico de los diagnósticos tiene hoy consultas abiertas a las
    /// 08:00 (sin diagnósticos), 08:30 y 09:30 (con E11.9 principal) y una cerrada a las 09:00; la
    /// consulta se indica por la hora de su cita. El código se guarda en mayúsculas y sin espacios, y
    /// las observaciones en blanco quedan nulas. Al final se revisan los diagnósticos de la consulta:
    /// los rechazos no guardan nada.
    /// </summary>
    [Theory]
    [InlineData(Medico, "08:00", "E11.9", "PRINCIPAL", "DEFINITIVO", "Control de glucosa", HttpStatusCode.Created,
        "E11.9 Diabetes mellitus tipo 2 sin complicaciones PRINCIPAL DEFINITIVO Control de glucosa",
        "E11.9 · Principal · Definitivo · Control de glucosa")]
    [InlineData(Medico, "09:30", " j00 ", "SECUNDARIO", "PRESUNTIVO", "  ", HttpStatusCode.Created,
        "J00 Rinofaringitis aguda (resfriado común) SECUNDARIO PRESUNTIVO -", ConPrincipal + "; J00 · Secundario · Presuntivo · -")]
    [InlineData(Medico, "08:30", "I10", "PRINCIPAL", "DEFINITIVO", null, HttpStatusCode.BadRequest, MensajesError.PrincipalDuplicado, ConPrincipal)]
    [InlineData(Medico, "08:30", "E11.9", "SECUNDARIO", "DEFINITIVO", null, HttpStatusCode.Conflict, MensajesError.DiagnosticoDuplicado, ConPrincipal)]
    [InlineData(Medico, "08:30", "Z99.9", "SECUNDARIO", "PRESUNTIVO", null, HttpStatusCode.NotFound, MensajesError.CodigoCie10NoEncontrado, ConPrincipal)]
    [InlineData(Medico, "08:30", "I10", "OTRO", "PRESUNTIVO", null, HttpStatusCode.BadRequest, "El campo tipo no tiene un valor permitido.", ConPrincipal)]
    [InlineData(Medico, "09:00", "I10", "PRINCIPAL", "DEFINITIVO", null, HttpStatusCode.BadRequest, MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medico, DeOtroMedico, "I10", "PRINCIPAL", "DEFINITIVO", null, HttpStatusCode.BadRequest, MensajesError.ConsultaDeOtroMedico, Sin)]
    [InlineData(Medico, Inexistente, "I10", "PRINCIPAL", "DEFINITIVO", null, HttpStatusCode.NotFound, MensajesError.ConsultaNoEncontrada, Sin)]
    [InlineData(UsuariosPrueba.RecepcionDiagnosticos, "08:30", "I10", "SECUNDARIO", "DEFINITIVO", null, HttpStatusCode.Forbidden,
        MensajesError.SinPermiso, ConPrincipal)]
    public async Task RegistrarDiagnostico(
        string usuario,
        string consulta,
        string codigo,
        string tipo,
        string certeza,
        string? observaciones,
        HttpStatusCode codigoHttp,
        string resultado,
        string guardados)
    {
        var claveConsulta = await ClaveConsultaAsync(fabrica.CadenaConexion, consulta);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(
            Rutas.Diagnosticos(claveConsulta), new { codigoCie10 = codigo, tipo, certeza, observaciones });

        Assert.Equal(codigoHttp, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json, claveConsulta));
        Assert.Equal(guardados, await ConsultasPrueba.DiagnosticosAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Registrar diagnósticos no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task Diagnosticos_SinToken_Regresa401(string claveConsulta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.PostJsonAsync(Rutas.Diagnosticos(Guid.Parse(claveConsulta)), new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>La consulta de hoy del médico de los diagnósticos a esa hora (<c>HH:mm</c>), la de otro médico o una que no existe.</summary>
    public static Task<Guid> ClaveConsultaAsync(string cadena, string consulta) => consulta switch
    {
        Inexistente => Task.FromResult(Guid.NewGuid()),
        DeOtroMedico => ConsultasPrueba.ClaveConsultaAsync(cadena, UsuariosPrueba.MedicaAgendaDia, new TimeOnly(8, 30)),
        _ => ConsultasPrueba.ClaveConsultaAsync(cadena, UsuariosPrueba.MedicoDiagnostico, TimeOnly.Parse(consulta, CultureInfo.InvariantCulture)),
    };

    /// <summary>"código descripción TIPO CERTEZA observaciones" del diagnóstico, si es de la consulta pedida, o los errores.</summary>
    private static string Resumir(JsonDocument json, Guid claveConsulta)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var diagnostico = ApiCliente.Atributos(json);
        Assert.Equal(claveConsulta, diagnostico.GetProperty("claveConsulta").GetGuid());
        Assert.NotEqual(Guid.Empty, diagnostico.GetProperty("clave").GetGuid());
        return string.Join(" ",
            diagnostico.GetProperty("codigoCie10").GetString(),
            diagnostico.GetProperty("descripcion").GetString(),
            diagnostico.GetProperty("tipo").GetString(),
            diagnostico.GetProperty("certeza").GetString(),
            diagnostico.GetProperty("observaciones").GetString() ?? "-");
    }
}
