using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using F = ConsultaExterna.Api.Test.Helpers.ReferenciasFalso;
using R = ConsultaExterna.Api.Test.BaseDatos.ReferenciaPrueba;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class ReferenciasControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoReferencia;

    /// <summary>En los resultados esperados, el folio de Consulta Externa y el que dio el destino a la referencia emitida.</summary>
    private const string Folio = "{folio}";
    private const string FolioDestino = "{destino}";

    private const string Referida = " · " + Folio + " · " + FolioDestino + " · 2026-12-10T15:00:00Z";
    private const string Sin = "sin referencias";
    private const string NoEnviada = "no enviada";
    private const string Diabetes = "E11.9 Diabetes mellitus tipo 2 sin complicaciones";
    private const string Hipertension = "I10 Hipertensión esencial (primaria)";
    private const string Fecha = " · 2026-12-10T15:00:00Z";

    /// <summary>El prefijo del folio que da cada destino (<see cref="ReferenciasFalso"/>).</summary>
    private static readonly Dictionary<string, string> Prefijos = new()
    {
        ["QUIROFANO"] = F.PrefijoQuirofano,
        ["PISO_HOSPITALARIO"] = F.PrefijoPisoHospitalario,
        ["URGENCIAS"] = F.PrefijoUrgencias,
        ["TRABAJO_SOCIAL"] = F.PrefijoTrabajoSocial,
    };

    /// <summary>
    /// CU-18 · Referir paciente a otro servicio. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La
    /// consulta se indica por la hora de su cita con el médico de la referencia (<see cref="ReferenciaPrueba"/>),
    /// o es la de otro médico, o no existe. La referencia llega como "destino|motivo|código|prioridad", y
    /// un campo vacío no se envía; el motivo decide qué responde el destino (<see cref="ReferenciasFalso"/>).
    /// Se revisan la respuesta, las referencias guardadas de la consulta y la que recibió el destino: los
    /// rechazos no guardan nada, y los que ocurren antes del envío no la envían. Cada destino prueba su 503.
    /// </summary>
    [Theory]
    [InlineData(Medico, R.Quirofano, "QUIROFANO|Colecistitis crónica litiásica|E11.9|PREFERENTE", HttpStatusCode.Created,
        "QUIROFANO", "Quirofano · Colecistitis crónica litiásica · E11.9 · Preferente" + Referida, "PREFERENTE · " + Diabetes + Fecha)]
    [InlineData(Medico, R.PisoHospitalario, "PISO_HOSPITALARIO| Descontrol hipertensivo | I10 |ORDINARIA", HttpStatusCode.Created,
        "PISO_HOSPITALARIO", "PisoHospitalario · Descontrol hipertensivo · I10 · Ordinaria" + Referida, "ORDINARIA · " + Hipertension + Fecha)]
    [InlineData(Medico, R.Urgencias, "URGENCIAS|Crisis hipertensiva|I10|URGENTE", HttpStatusCode.Created,
        "URGENCIAS", "Urgencias · Crisis hipertensiva · I10 · Urgente" + Referida, "URGENTE · " + Hipertension)]
    [InlineData(Medico, R.UrgenciasNormal, "URGENCIAS|Hiperglucemia sintomática|E11.9|PREFERENTE", HttpStatusCode.Created,
        "URGENCIAS", "Urgencias · Hiperglucemia sintomática · E11.9 · Preferente" + Referida, "NORMAL · " + Diabetes)]
    [InlineData(Medico, R.TrabajoSocial, "TRABAJO_SOCIAL|Sin red de apoyo para su tratamiento|E11.9|ORDINARIA", HttpStatusCode.Created,
        "TRABAJO_SOCIAL", "TrabajoSocial · Sin red de apoyo para su tratamiento · E11.9 · Ordinaria" + Referida, "ORDINARIA · " + Diabetes + Fecha)]
    [InlineData(Medico, R.Validacion, "CARDIOLOGIA|Soplo|I10|ORDINARIA", HttpStatusCode.BadRequest,
        "El campo servicioDestino no tiene un valor permitido.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, "QUIROFANO|Hernia inguinal|E11.9|BAJA", HttpStatusCode.BadRequest,
        "El campo prioridad no tiene un valor permitido.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, "QUIROFANO| |E11.9|ORDINARIA", HttpStatusCode.BadRequest,
        "El campo motivo es obligatorio.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, "|||", HttpStatusCode.BadRequest,
        "El campo motivo es obligatorio. El campo prioridad es obligatorio. El campo codigoCie10 es obligatorio. El campo servicioDestino es obligatorio.",
        Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, "QUIROFANO|Rinofaringitis complicada|J00|ORDINARIA", HttpStatusCode.BadRequest,
        MensajesError.DiagnosticoAjeno, Sin, NoEnviada)]
    [InlineData(Medico, R.Rechazada, "PISO_HOSPITALARIO|" + F.MotivoRechazado + "|E11.9|ORDINARIA", HttpStatusCode.BadRequest,
        "Piso Hospitalario rechazó la referencia: " + F.MotivoCupo + "; " + F.MotivoDatos, Sin, "ORDINARIA · " + Diabetes + Fecha)]
    [InlineData(Medico, R.Fallas, "QUIROFANO|" + F.FallaConError + "|E11.9|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.QuirofanoNoDisponible, Sin, "ORDINARIA · " + Diabetes + Fecha)]
    [InlineData(Medico, R.Fallas, "QUIROFANO|" + F.FallaNula + "|E11.9|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.QuirofanoNoDisponible, Sin, "ORDINARIA · " + Diabetes + Fecha)]
    [InlineData(Medico, R.Fallas, "PISO_HOSPITALARIO|" + F.FallaSinConexion + "|E11.9|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.PisoHospitalarioNoDisponible, Sin, "ORDINARIA · " + Diabetes + Fecha)]
    [InlineData(Medico, R.Fallas, "URGENCIAS|" + F.FallaLenta + "|E11.9|URGENTE", HttpStatusCode.ServiceUnavailable,
        MensajesError.UrgenciasNoDisponible, Sin, "URGENTE · " + Diabetes)]
    [InlineData(Medico, R.Fallas, "TRABAJO_SOCIAL|" + F.FallaInvalida + "|E11.9|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.TrabajoSocialNoDisponible, Sin, "ORDINARIA · " + Diabetes + Fecha)]
    [InlineData(Medico, R.Cerrada, "QUIROFANO|Apendicitis|E11.9|URGENTE", HttpStatusCode.BadRequest,
        MensajesError.ConsultaCerrada, Sin, NoEnviada)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, "QUIROFANO|Lipoma|E11.9|ORDINARIA", HttpStatusCode.BadRequest,
        MensajesError.ConsultaDeOtroMedico, Sin, NoEnviada)]
    [InlineData(Medico, ClavesConsulta.Inexistente, "QUIROFANO|Quiste sebáceo|E11.9|ORDINARIA", HttpStatusCode.NotFound,
        MensajesError.ConsultaNoEncontrada, Sin, NoEnviada)]
    [InlineData(UsuariosPrueba.RecepcionReferencia, R.Validacion, "QUIROFANO|Hernia umbilical|E11.9|ORDINARIA", HttpStatusCode.Forbidden,
        MensajesError.SinPermiso, Sin, NoEnviada)]
    public async Task ReferirPaciente(
        string usuario,
        string consulta,
        string referencia,
        HttpStatusCode codigo,
        string respuestaEsperada,
        string guardadas,
        string enviada)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReferencia, consulta);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Referencias(claveConsulta), Cuerpo(referencia));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        var (resumen, emitida) = Resumir(json, claveConsulta);
        Assert.Equal(respuestaEsperada, resumen);
        Assert.Equal(Reemplazar(guardadas, emitida), await ConsultasPrueba.ReferenciasAsync(fabrica.CadenaConexion, claveConsulta));
        var campos = referencia.Split('|');
        Assert.Equal(enviada, await ResumirEnviadaAsync(campos[0], campos[1].Trim(), emitida));
    }

    /// <summary>Referir pacientes no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task ReferirPaciente_SinToken_Regresa401(string claveConsulta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.PostJsonAsync(Rutas.Referencias(Guid.Parse(claveConsulta)), Cuerpo("QUIROFANO|Hernia|E11.9|ORDINARIA"));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>El cuerpo con los campos de "destino|motivo|código|prioridad"; los vacíos no se envían.</summary>
    private static Dictionary<string, object> Cuerpo(string referencia) =>
        new List<string> { "servicioDestino", "motivo", "codigoCie10", "prioridad" }
            .Zip(referencia.Split('|'))
            .Where(campo => campo.Second.Length > 0)
            .ToDictionary(campo => campo.First, campo => (object)campo.Second);

    /// <summary>
    /// El destino de la referencia emitida, si su folio de destino es el que dio el destino y el suyo
    /// tiene el formato de Consulta Externa, o los errores. Regresa además la referencia emitida.
    /// </summary>
    private static (string Resumen, Emitida? Emitida) Resumir(JsonDocument json, Guid claveConsulta)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return (string.Join(" ", errores.EnumerateArray().Select(error => error.GetString())), null);
        }

        Assert.Equal(TiposRecurso.Referencia, json.RootElement.GetProperty("data").GetProperty("type").GetString());
        var referencia = ApiCliente.Atributos(json);
        Assert.Equal(claveConsulta, referencia.GetProperty("claveConsulta").GetGuid());
        var servicio = referencia.GetProperty("servicioDestino").GetString()!;
        var emitida = new Emitida(
            referencia.GetProperty("clave").GetGuid(),
            referencia.GetProperty("folio").GetString()!,
            referencia.GetProperty("folioDestino").GetString()!);
        Assert.Matches(@"^CE-REF-2026-\d{6}$", emitida.Folio);
        var identificador = servicio == "URGENCIAS" ? emitida.Folio : emitida.Clave.ToString();
        Assert.Equal(F.Folio(Prefijos[servicio], identificador), emitida.FolioDestino);
        return (servicio, emitida);
    }

    private static string Reemplazar(string texto, Emitida? emitida) =>
        emitida is null ? texto : texto.Replace(Folio, emitida.Folio).Replace(FolioDestino, emitida.FolioDestino);

    /// <summary>
    /// "PRIORIDAD · diagnóstico · fecha en UTC" de la referencia que recibió el destino con ese motivo, o
    /// "no enviada"; la de Urgencias no lleva fecha. Revisa además el origen, el paciente, el médico y que
    /// la clave (o, en Urgencias, el folio) sea la que respondió la API.
    /// </summary>
    private async Task<string> ResumirEnviadaAsync(string servicio, string motivo, Emitida? emitida)
    {
        if (!Prefijos.TryGetValue(servicio, out var prefijo) || F.Recibida(prefijo, motivo) is not { } recibida)
        {
            return NoEnviada;
        }

        var prioridad = recibida.GetProperty("prioridad").GetString();
        if (servicio == "URGENCIAS")
        {
            Assert.Equal(ModuloHospital.Codigo, recibida.GetProperty("moduloOrigen").GetString());
            Assert.Equal(Guid.Parse(PacientesPrueba.ClaveReferencia), recibida.GetProperty("pacienteUuid").GetGuid());
            Assert.Equal(
                await ConsultasPrueba.ClaveMedicoAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReferencia),
                recibida.GetProperty("personalUuid").GetGuid());
            Assert.True(emitida is null || emitida.Folio == recibida.GetProperty("folioReferencia").GetString());
            return $"{prioridad} · {recibida.GetProperty("diagnostico").GetString()}";
        }

        Assert.Equal(ModuloHospital.ServicioOrigen, recibida.GetProperty("servicioOrigen").GetString());
        Assert.Equal(Guid.Parse(PacientesPrueba.ClaveReferencia), recibida.GetProperty("clavePaciente").GetGuid());
        Assert.Equal(UsuariosPrueba.MedicoDeLaReferencia, recibida.GetProperty("medico").GetProperty("nombre").GetString());
        Assert.Equal(UsuariosPrueba.CedulaMedicoReferencia, recibida.GetProperty("medico").GetProperty("cedulaProfesional").GetString());
        Assert.True(emitida is null || emitida.Clave == recibida.GetProperty("clave").GetGuid());
        var diagnostico = recibida.GetProperty("diagnostico");
        return $"{prioridad} · {diagnostico.GetProperty("codigoCie10").GetString()} {diagnostico.GetProperty("descripcion").GetString()} · " +
            recibida.GetProperty("fechaReferencia").GetString();
    }

    private sealed record Emitida(Guid Clave, string Folio, string FolioDestino);
}
