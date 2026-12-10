using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class PacientesControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Recepcion = UsuariosPrueba.RecepcionPacientes;

    /// <summary>
    /// CU-03 · Buscar paciente derechohabiente. Trabajo Social lo sustituye un handler falso que
    /// responde según ENV-001: conoce a dos personas y simula un error, una conexión caída, un tiempo
    /// de espera agotado, un cuerpo que no sigue el contrato y un cuerpo nulo. Una CURP vacía no se envía.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, PacientesPrueba.CurpVigente, HttpStatusCode.OK,
        PacientesPrueba.ClaveVigente + " Juan Pérez García " + PacientesPrueba.CurpVigente + " 1980-01-01 HOMBRE True 2027-06-30")]
    [InlineData(Recepcion, PacientesPrueba.CurpSinVigencia, HttpStatusCode.OK,
        PacientesPrueba.ClaveSinVigencia + " Ana López " + PacientesPrueba.CurpSinVigencia + " 1975-03-15 MUJER False ")]
    [InlineData(Recepcion, "", HttpStatusCode.BadRequest, "El campo curp es obligatorio.")]
    [InlineData(Recepcion, "PEGJ800101HDGRRN0", HttpStatusCode.BadRequest, MensajesError.CurpInvalida)]
    [InlineData(Recepcion, "pegj800101hdgrrn09", HttpStatusCode.BadRequest, MensajesError.CurpInvalida)]
    [InlineData(Recepcion, PacientesPrueba.CurpDesconocida, HttpStatusCode.NotFound, MensajesError.PacienteNoEncontrado)]
    [InlineData(Recepcion, PacientesPrueba.CurpConError, HttpStatusCode.ServiceUnavailable, MensajesError.TrabajoSocialNoDisponible)]
    [InlineData(Recepcion, PacientesPrueba.CurpSinConexion, HttpStatusCode.ServiceUnavailable, MensajesError.TrabajoSocialNoDisponible)]
    [InlineData(Recepcion, PacientesPrueba.CurpSinRespuesta, HttpStatusCode.ServiceUnavailable, MensajesError.TrabajoSocialNoDisponible)]
    [InlineData(Recepcion, PacientesPrueba.CurpRespuestaInvalida, HttpStatusCode.ServiceUnavailable, MensajesError.TrabajoSocialNoDisponible)]
    [InlineData(Recepcion, PacientesPrueba.CurpCuerpoNulo, HttpStatusCode.ServiceUnavailable, MensajesError.TrabajoSocialNoDisponible)]
    [InlineData(UsuariosPrueba.MedicoPacientes, PacientesPrueba.CurpVigente, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task BuscarPaciente(string usuario, string curp, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(curp.Length == 0 ? Rutas.Pacientes : $"{Rutas.Pacientes}?curp={curp}");

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json));
    }

    [Theory]
    [InlineData(Rutas.Pacientes)]
    public async Task BuscarPaciente_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"clave nombre curp fechaNacimiento sexo vigente vigenteHasta", o los errores de la respuesta.</summary>
    private static string Resumir(JsonDocument json)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        Assert.Equal(TiposRecurso.Paciente, json.RootElement.GetProperty("data").GetProperty("type").GetString());
        var paciente = ApiCliente.Atributos(json);
        var campos = new List<string> { "clave", "nombre", "curp", "fechaNacimiento", "sexo", "vigente", "vigenteHasta" };
        return string.Join(" ", campos.Select(campo => paciente.GetProperty(campo).ToString()));
    }
}
