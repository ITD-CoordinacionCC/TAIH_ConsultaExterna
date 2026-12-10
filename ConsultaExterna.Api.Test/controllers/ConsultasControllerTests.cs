using System.Globalization;
using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using S = ConsultaExterna.Api.Test.Helpers.SolicitudConsulta;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class ConsultasControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoConsultas;
    private const string Valida = "Abierta · PrimeraVez · Dolor de cabeza · 120/80 · 78 · 16 · 36.6 · 97 · 82.50 · 170";
    private const string Sembrada = "Abierta · Subsecuente · Control · 118/76 · 70 · 15 · 36.4 · 98 · 70.00 · 165";

    /// <summary>
    /// CU-09 · Iniciar consulta. El médico de las consultas tiene hoy citas en espera a las 08:00 y
    /// 10:30, una agendada a las 09:00 y una en consulta, con su consulta, a las 09:30. La cita se
    /// indica por su hora. Al final se revisan la cita y su consulta: los rechazos no cambian la cita
    /// ni guardan consulta.
    /// </summary>
    [Theory]
    [InlineData(Medico, "08:00", S.Valida, HttpStatusCode.Created, "ABIERTA 2026-12-10T15:00:00Z", "EnConsulta · 2026-12-10T14:30:00Z", Valida)]
    [InlineData(Medico, "09:00", S.Valida, HttpStatusCode.BadRequest, MensajesError.CitaNoEnEspera, "Agendada · sin llegada", "sin consulta")]
    [InlineData(Medico, "09:30", S.Valida, HttpStatusCode.Conflict, MensajesError.CitaConConsulta, "EnConsulta · 2026-12-10T14:40:00Z", Sembrada)]
    [InlineData(UsuariosPrueba.MedicoAgendaDia, "10:30", S.Valida, HttpStatusCode.BadRequest, MensajesError.CitaDeOtroMedico,
        "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    [InlineData(Medico, S.CitaInexistente, S.Valida, HttpStatusCode.NotFound, MensajesError.CitaNoEncontrada, "sin cita", "sin consulta")]
    [InlineData(Medico, "10:30", S.FrecuenciaFueraDeRango, HttpStatusCode.BadRequest, "El campo frecuenciaCardiaca debe estar entre 20 y 250.",
        "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    [InlineData(Medico, "10:30", S.DiastolicaMayor, HttpStatusCode.BadRequest, MensajesError.DiastolicaNoMenor,
        "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    [InlineData(Medico, "10:30", S.TemperaturaFueraDeRango, HttpStatusCode.BadRequest, "El campo temperatura debe estar entre 30.0 y 45.0.",
        "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    [InlineData(Medico, "10:30", S.SinSignos, HttpStatusCode.BadRequest, "El campo signosVitales es obligatorio.",
        "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    [InlineData(Medico, "10:30", S.TipoInvalido, HttpStatusCode.BadRequest, "El campo tipoConsulta no tiene un valor permitido.",
        "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    [InlineData(UsuariosPrueba.RecepcionConsultas, "10:30", S.Valida, HttpStatusCode.Forbidden, MensajesError.SinPermiso,
        "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    public async Task IniciarConsulta(
        string usuario, string hora, string variante, HttpStatusCode codigo, string resultado, string estadoCita, string consulta)
    {
        var claveCita = await ClaveCitaAsync(fabrica.CadenaConexion, hora);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Consultas, S.Cuerpo(claveCita, variante));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json, claveCita));
        Assert.Equal(estadoCita, await ConsultasPrueba.EstadoCitaAsync(fabrica.CadenaConexion, claveCita));
        Assert.Equal(consulta, await ConsultasPrueba.ConsultaDeCitaAsync(fabrica.CadenaConexion, claveCita));
    }

    /// <summary>Iniciar consulta no responde sin token.</summary>
    [Theory]
    [InlineData(Rutas.Consultas)]
    public async Task Consultas_SinToken_Regresa401(string ruta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.PostJsonAsync(ruta, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>La clave de la cita de hoy del médico de las consultas a esa hora, o una nueva si no se indica hora.</summary>
    public static async Task<Guid> ClaveCitaAsync(string cadena, string hora)
    {
        if (hora == S.CitaInexistente)
        {
            return Guid.NewGuid();
        }

        var espacio = await ConsultasPrueba.ClaveEspacioAsync(
            cadena, UsuariosPrueba.MedicoConsulta, HorariosPrueba.FechaDisponibilidad, TimeOnly.Parse(hora, CultureInfo.InvariantCulture));
        return await ConsultasPrueba.ClaveCitaAsync(cadena, espacio);
    }

    /// <summary>"ESTADO inicioEn" de la consulta abierta, si es de la cita que se pidió, o los errores.</summary>
    private static string Resumir(JsonDocument json, Guid claveCita)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var atributos = ApiCliente.Atributos(json);
        Assert.Equal(claveCita, atributos.GetProperty("claveCita").GetGuid());
        Assert.NotEqual(Guid.Empty, atributos.GetProperty("clave").GetGuid());
        return $"{atributos.GetProperty("estado").GetString()} {atributos.GetProperty("inicioEn").GetString()}";
    }
}
