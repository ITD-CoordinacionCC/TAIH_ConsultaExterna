using System.Globalization;
using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class HistorialControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoHistorial;
    private const string ConHistorial = PacientesPrueba.ClaveHistorial;
    private const string Cerrada = " " + UsuariosPrueba.MedicoDelHistorial + " CERRADA -";

    /// <summary>Las diez consultas más recientes: la abierta de hoy y las nueve últimas del 2026-12-09.</summary>
    private const string PaginaUno =
        "12-10 16:05 " + UsuariosPrueba.MedicaPreventivas + " ABIERTA E11.9 PRINCIPAL, I10 SECUNDARIO; " +
        "12-09 18:30" + Cerrada + "; 12-09 18:00" + Cerrada + "; 12-09 17:30" + Cerrada + "; " +
        "12-09 17:00" + Cerrada + "; 12-09 16:30" + Cerrada + "; 12-09 16:00" + Cerrada + "; " +
        "12-09 15:30" + Cerrada + "; 12-09 15:00" + Cerrada + "; 12-09 14:30" + Cerrada;

    /// <summary>
    /// CU-13 · Consultar historial de consultas del paciente. El paciente del historial tiene once
    /// consultas de dos médicos (ver <see cref="HistorialPrueba"/>), en páginas de diez, de la más
    /// reciente a la más antigua; cualquier médico las ve. Cada consulta se resume como "MM-dd HH:mm
    /// (UTC) médico ESTADO diagnósticos", seguido de " · folio folioFarmacia ESTADO" si tiene receta y
    /// de " · TIPO región PRIORIDAD folio" por estudio si tiene estudios.
    /// Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Medico, ConHistorial, "1", HttpStatusCode.OK, PaginaUno)]
    [InlineData(UsuariosPrueba.MedicoNotas, ConHistorial, "2", HttpStatusCode.OK,
        "12-09 14:00" + " " + UsuariosPrueba.MedicoDelHistorial + " CERRADA J00 PRINCIPAL · " +
        RecetaPrueba.FolioHistorial + " " + RecetaPrueba.FolioFarmaciaSembrado + " LISTA_PARA_RECOGER · " +
        "ULTRASONIDO Abdomen superior ORDINARIA " + EstudioPrueba.FolioSembrado + "; RADIOGRAFIA Tórax PREFERENTE " + EstudioPrueba.FolioRadiografia)]
    [InlineData(Medico, ConHistorial, "3", HttpStatusCode.OK, "")]
    [InlineData(Medico, PacientesPrueba.ClaveSinHistorial, "1", HttpStatusCode.OK, "")]
    [InlineData(Medico, ConHistorial, "0", HttpStatusCode.BadRequest, "El campo pagina debe ser 1 o mayor.")]
    [InlineData(Medico, ConHistorial, "uno", HttpStatusCode.BadRequest, "El campo pagina no tiene un valor válido.")]
    [InlineData(Medico, ConHistorial, null, HttpStatusCode.BadRequest, "El campo pagina es obligatorio.")]
    [InlineData(UsuariosPrueba.RecepcionHistorial, ConHistorial, "1", HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ConsultarHistorial(string usuario, string clavePaciente, string? pagina, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.Historial(Guid.Parse(clavePaciente), pagina));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json));
    }

    /// <summary>El historial no responde sin token.</summary>
    [Theory]
    [InlineData(ConHistorial, "1")]
    public async Task Historial_SinToken_Regresa401(string clavePaciente, string pagina)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.GetAsync(Rutas.Historial(Guid.Parse(clavePaciente), pagina));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>Las consultas de la página, separadas por "; ", o los errores.</summary>
    private static string Resumir(JsonDocument json)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        return string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray().Select(recurso =>
        {
            var consulta = recurso.GetProperty("attributes");
            Assert.NotEqual(Guid.Empty, consulta.GetProperty("clave").GetGuid());
            var diagnosticos = consulta.GetProperty("diagnosticos").EnumerateArray()
                .Select(diagnostico => $"{diagnostico.GetProperty("codigoCie10").GetString()} {diagnostico.GetProperty("tipo").GetString()}")
                .ToList();
            return $"{consulta.GetProperty("inicioEn").GetDateTimeOffset().UtcDateTime.ToString("MM-dd HH:mm", CultureInfo.InvariantCulture)} " +
                $"{consulta.GetProperty("nombreMedico").GetString()} {consulta.GetProperty("estado").GetString()} " +
                (diagnosticos.Count == 0 ? "-" : string.Join(", ", diagnosticos)) +
                (consulta.GetProperty("receta").ValueKind == JsonValueKind.Null ? string.Empty : " · " + HojaIndicacionesControllerTests.ResumirReceta(consulta.GetProperty("receta"))) +
                (consulta.GetProperty("estudiosSolicitados").GetArrayLength() == 0
                    ? string.Empty
                    : " · " + HojaIndicacionesControllerTests.ResumirEstudios(consulta.GetProperty("estudiosSolicitados")));
        }));
    }
}
