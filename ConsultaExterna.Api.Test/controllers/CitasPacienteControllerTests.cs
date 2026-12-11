using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class CitasPacienteControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    /// <summary>
    /// REC-001 · Trabajo Social consulta las citas de un paciente con su cuenta de servicio. Llegan todas,
    /// en cualquier estado, en orden de fecha y hora, como "fecha hora especialidad estado asistió". El
    /// paciente de la agenda tiene hoy una cita atendida, una en consulta y una en espera (con llegada),
    /// una agendada y una cancelada, y otra agendada el 2026-12-18. Un paciente sin citas regresa una
    /// lista vacía; una clave que no es UUID no encuentra la ruta.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.ServicioCitasPaciente, PacientesPrueba.ClaveAgenda, HttpStatusCode.OK,
        "2026-12-10 08:00:00 Medicina General ATENDIDA True; 2026-12-10 08:30:00 Medicina General EN_CONSULTA True; " +
        "2026-12-10 09:00:00 Medicina General EN_ESPERA True; 2026-12-10 09:30:00 Medicina General AGENDADA False; " +
        "2026-12-10 10:00:00 Medicina General CANCELADA False; 2026-12-18 08:00:00 Medicina General AGENDADA False")]
    [InlineData(UsuariosPrueba.ServicioCitasPaciente, PacientesPrueba.ClaveDesconocida, HttpStatusCode.OK, "")]
    [InlineData(UsuariosPrueba.ServicioCitasPaciente, "no-es-uuid", HttpStatusCode.NotFound, "")]
    [InlineData(UsuariosPrueba.RecepcionCitasPaciente, PacientesPrueba.ClaveAgenda, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ConsultarCitasPaciente(string usuario, string paciente, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.CitasPacienteExterna(paciente));

        Assert.Equal(codigo, respuesta.StatusCode);
        Assert.Equal(resultado, await ResumirAsync(respuesta));
    }

    [Theory]
    [InlineData(PacientesPrueba.ClaveAgenda)]
    public async Task ConsultarCitasPaciente_SinToken_Regresa401(string paciente)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(Rutas.CitasPacienteExterna(paciente));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>Las citas de la lista unidas con "; ", los errores unidos con "; " o vacío si no hay cuerpo.</summary>
    private static async Task<string> ResumirAsync(HttpResponseMessage respuesta)
    {
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        if (cuerpo.Length == 0)
        {
            return string.Empty;
        }

        using var json = JsonDocument.Parse(cuerpo);
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join("; ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        return string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray().Select(recurso =>
        {
            Assert.Equal(TiposRecurso.Cita, recurso.GetProperty("type").GetString());
            var cita = recurso.GetProperty("attributes");
            return $"{cita.GetProperty("fecha").GetString()} {cita.GetProperty("horaInicio").GetString()} " +
                $"{cita.GetProperty("especialidad").GetString()} {cita.GetProperty("estado").GetString()} {cita.GetProperty("asistio").GetBoolean()}";
        }));
    }
}
