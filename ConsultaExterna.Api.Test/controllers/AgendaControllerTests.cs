using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class AgendaControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Sara = UsuariosPrueba.MedicoAgendaDia;

    /// <summary>
    /// CU-08 · Consultar agenda del médico. La médica de la agenda tiene hoy, 2026-12-10, una cita
    /// atendida, una en consulta, una en espera, una agendada y una cancelada, y otra agendada el
    /// 2026-12-18. La agenda trae solo las citas del médico del token, sin las canceladas, en orden de
    /// hora, con la clave del paciente, con la llegada en UTC ("-" si no llegó) y con la clave y el tipo
    /// de su consulta si se inició; la atendida y la en consulta tienen consulta subsecuente. El médico
    /// sin catálogo no tiene citas. Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Sara, "2026-12-10", HttpStatusCode.OK,
        "08:00:00-08:30:00 Ana Ruiz Soto Consultorio 4 ATENDIDA 2026-12-10T13:55:00Z consulta SUBSECUENTE; " +
        "08:30:00-09:00:00 Beto Lara Gil Consultorio 4 EN_CONSULTA 2026-12-10T14:25:00Z consulta SUBSECUENTE; " +
        "09:00:00-09:30:00 Carla Mena Paz Consultorio 4 EN_ESPERA 2026-12-10T14:50:00Z sin consulta; " +
        "09:30:00-10:00:00 Darío Vega Ruiz Consultorio 4 AGENDADA - sin consulta")]
    [InlineData(Sara, "2026-12-18", HttpStatusCode.OK, "08:00:00-08:30:00 Fabio Cruz Leal Consultorio 4 AGENDADA - sin consulta")]
    [InlineData(Sara, "2026-12-11", HttpStatusCode.OK, "")]
    [InlineData(UsuariosPrueba.MedicoSinPermisoCitas, "2026-12-10", HttpStatusCode.OK, "")]
    [InlineData(Sara, "", HttpStatusCode.BadRequest, "El campo fecha es obligatorio.")]
    [InlineData(UsuariosPrueba.RecepcionAgenda, "2026-12-10", HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ConsultarAgenda(string usuario, string fecha, HttpStatusCode codigo, string resultado)
    {
        var hoy = HorariosPrueba.FechaDisponibilidad;
        var antes = await ConsultasPrueba.ContarCitasAsync(fabrica.CadenaConexion, hoy);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync($"{Rutas.Agenda}?fecha={fecha}");

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json));
        Assert.Equal(antes, await ConsultasPrueba.ContarCitasAsync(fabrica.CadenaConexion, hoy));
    }

    /// <summary>La agenda no responde sin token.</summary>
    [Theory]
    [InlineData(Rutas.Agenda + "?fecha=2026-12-10")]
    public async Task Agenda_SinToken_Regresa401(string ruta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"horario paciente consultorio ESTADO llegada" de cada cita, separadas por "; ", o los errores.</summary>
    private static string Resumir(JsonDocument json) =>
        json.RootElement.TryGetProperty("errors", out var errores)
            ? string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()))
            : string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray()
                .Select(recurso => recurso.GetProperty("attributes"))
                .Select(DelPacienteDeLaAgenda)
                .Select(cita => string.Join(" ",
                    $"{cita.GetProperty("horaInicio").GetString()}-{cita.GetProperty("horaFin").GetString()}",
                    cita.GetProperty("nombrePaciente").GetString(),
                    cita.GetProperty("consultorio").GetProperty("nombre").GetString(),
                    cita.GetProperty("estado").GetString(),
                    cita.GetProperty("llegadaEn").GetString() ?? "-",
                    cita.GetProperty("claveConsulta").ValueKind == JsonValueKind.Null
                        ? "sin consulta"
                        : $"consulta {cita.GetProperty("tipoConsulta").GetString()}")));

    /// <summary>Todas las citas de la médica de la agenda son del mismo paciente; la agenda trae su clave (CU-13).</summary>
    private static JsonElement DelPacienteDeLaAgenda(JsonElement cita)
    {
        Assert.Equal(Guid.Parse(PacientesPrueba.ClaveAgenda), cita.GetProperty("clavePaciente").GetGuid());
        return cita;
    }
}
