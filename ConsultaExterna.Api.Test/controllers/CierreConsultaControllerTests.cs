using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using C = ConsultaExterna.Api.Test.BaseDatos.CierrePrueba;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class CierreConsultaControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoCierre;
    private const string Plan = "Dieta, ejercicio y control en 30 días";

    /// <summary>En los resultados esperados, el folio de la nota de la consulta.</summary>
    private const string Folio = "{folio}";

    private const string Abierta = "Abierta · EnConsulta";
    private const string NoEnviada = "no enviada";
    private const string Nota = "CE · " + Folio + " · NOTA_MEDICA · CONSULTA · 2026-12-10T09:00:00 · 2026-12-10T08:55:00 · ";
    private const string Valoracion = "Medicina General · Control de glucosa · TA 130/85";

    /// <summary>
    /// CU-19 · Cerrar consulta y enviarla al expediente. Hoy es 2026-12-10 a las 09:00 en Durango
    /// (15:00 UTC). La consulta se indica por la hora de su cita (<see cref="CierrePrueba"/>); cada
    /// éxito usa la suya. El plan se guarda sin espacios a los lados. Se revisan la respuesta, lo que
    /// quedó guardado en la consulta y su cita, y la nota que recibió Expediente Clínico: los rechazos
    /// no cierran la consulta, y los que ocurren antes del envío no envían la nota.
    /// </summary>
    [Theory]
    [InlineData(Medico, C.Completa, " " + Plan + " ", "2027-01-10", HttpStatusCode.OK,
        "CERRADA EXP-" + Folio + " 2026-12-10T15:00:00Z",
        "Cerrada · " + Plan + " · 2027-01-10 · EXP-" + Folio + " · 2026-12-10T15:00:00Z · Atendida",
        Nota + "SUBSECUENTE · " + Valoracion + " · E11.9 PRINCIPAL DEFINITIVO, I10 SECUNDARIO PRESUNTIVO · SIN_CAMBIOS · ORIENTACION · " + Plan +
        " · " + RecetaPrueba.FolioCierre + ": 010.000.1042.00 850 mg ORAL Cada 12 horas 30d x2; 010.000.0429.00 100 mcg INHALADA Cada hora 1d x1 · " +
        EstudioPrueba.FolioSembrado + " ULTRASONIDO Abdomen superior; " + EstudioPrueba.FolioRadiografia + " RADIOGRAFIA Tórax · " +
        ReferenciaPrueba.FolioDestinoSembrado + " QUIROFANO " + ReferenciaPrueba.MotivoSembrado)]
    [InlineData(Medico, C.PrimeraVez, "Reposo", null, HttpStatusCode.OK,
        "CERRADA EXP-" + Folio + " 2026-12-10T15:00:00Z",
        "Cerrada · Reposo · - · EXP-" + Folio + " · 2026-12-10T15:00:00Z · Atendida",
        Nota + "PRIMERA_VEZ · " + Valoracion + " · E11.9 PRINCIPAL DEFINITIVO · sin nota · sin acciones · Reposo · sin receta · sin estudios · sin referencias")]
    [InlineData(Medico, C.SinPrincipal, Plan, null, HttpStatusCode.BadRequest, MensajesError.SinDiagnosticoPrincipal, Abierta, NoEnviada)]
    [InlineData(Medico, C.SinPrincipal, " ", null, HttpStatusCode.BadRequest, "El campo planManejo es obligatorio.", Abierta, NoEnviada)]
    [InlineData(Medico, C.Cerrada, Plan, null, HttpStatusCode.BadRequest, MensajesError.ConsultaCerrada,
        "Cerrada · Plan sembrado · - · EXP-SEMBRADO · 2026-12-10T15:10:00Z · Atendida", NoEnviada)]
    [InlineData(Medico, C.SinExpediente, Plan, "2026-12-10", HttpStatusCode.BadRequest, MensajesError.SeguimientoNoFuturo, Abierta, NoEnviada)]
    [InlineData(Medico, C.SinExpediente, Plan, null, HttpStatusCode.BadRequest, MensajesError.PacienteSinExpediente, Abierta, NoEnviada)]
    [InlineData(Medico, C.Fallecido, Plan, null, HttpStatusCode.BadRequest, MensajesError.PacienteFallecido, Abierta, NoEnviada)]
    [InlineData(Medico, C.ConError, Plan, null, HttpStatusCode.ServiceUnavailable, MensajesError.ExpedienteNoDisponible, Abierta, NoEnviada)]
    [InlineData(Medico, C.SinConexion, Plan, null, HttpStatusCode.ServiceUnavailable, MensajesError.ExpedienteNoDisponible, Abierta, NoEnviada)]
    [InlineData(Medico, C.Lenta, Plan, null, HttpStatusCode.ServiceUnavailable, MensajesError.ExpedienteNoDisponible, Abierta, NoEnviada)]
    [InlineData(Medico, C.Invalida, Plan, null, HttpStatusCode.ServiceUnavailable, MensajesError.ExpedienteNoDisponible, Abierta, NoEnviada)]
    [InlineData(Medico, C.Nula, Plan, null, HttpStatusCode.ServiceUnavailable, MensajesError.ExpedienteNoDisponible, Abierta, NoEnviada)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, Plan, null, HttpStatusCode.BadRequest, MensajesError.ConsultaDeOtroMedico, Abierta, NoEnviada)]
    [InlineData(Medico, ClavesConsulta.Inexistente, Plan, null, HttpStatusCode.NotFound, MensajesError.ConsultaNoEncontrada, "sin consulta", NoEnviada)]
    [InlineData(UsuariosPrueba.RecepcionCierre, C.SinPrincipal, Plan, null, HttpStatusCode.Forbidden, MensajesError.SinPermiso, Abierta, NoEnviada)]
    public async Task CerrarConsulta(
        string usuario,
        string consulta,
        string planManejo,
        string? fechaSeguimiento,
        HttpStatusCode codigo,
        string respuestaEsperada,
        string guardada,
        string notaEnviada)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDelCierre, consulta);
        var folio = await ConsultasPrueba.FolioNotaAsync(fabrica.CadenaConexion, claveConsulta) ?? string.Empty;
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Cierre(claveConsulta), new { planManejo, fechaSeguimiento });

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(respuestaEsperada.Replace(Folio, folio), Resumir(json, claveConsulta));
        Assert.Equal(guardada.Replace(Folio, folio), await ConsultasPrueba.CierreAsync(fabrica.CadenaConexion, claveConsulta));
        Assert.Equal(notaEnviada.Replace(Folio, folio), await ResumirNotaAsync(folio));
    }

    /// <summary>Cerrar consultas no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task CerrarConsulta_SinToken_Regresa401(string claveConsulta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.PostJsonAsync(Rutas.Cierre(Guid.Parse(claveConsulta)), new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"ESTADO folioExpediente cerradaEn" de la consulta cerrada, si es la pedida, o los errores.</summary>
    private static string Resumir(JsonDocument json, Guid claveConsulta)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var cerrada = ApiCliente.Atributos(json);
        Assert.Equal(claveConsulta, cerrada.GetProperty("clave").GetGuid());
        return $"{cerrada.GetProperty("estado").GetString()} {cerrada.GetProperty("folioExpediente").GetString()} " +
            cerrada.GetProperty("cerradaEn").GetString();
    }

    /// <summary>
    /// Lo esencial de la nota que recibió Expediente con ese folio, o "no enviada". Revisa además que
    /// lleve al paciente del cierre y al médico como autor.
    /// </summary>
    private async Task<string> ResumirNotaAsync(string folio)
    {
        if (ExpedienteFalso.Nota(folio) is not { } nota)
        {
            return NoEnviada;
        }

        Assert.Equal(Guid.Parse(PacientesPrueba.ClaveCierre), nota.GetProperty("pacienteUuid").GetGuid());
        Assert.Equal(
            await ConsultasPrueba.ClaveMedicoAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDelCierre),
            nota.GetProperty("autorPersonalUuid").GetGuid());
        var contenido = nota.GetProperty("contenido");

        var signos = contenido.GetProperty("signosVitales");
        var diagnosticos = contenido.GetProperty("diagnosticos").EnumerateArray().Select(diagnostico =>
            $"{diagnostico.GetProperty("codigoCie10").GetString()} {diagnostico.GetProperty("tipo").GetString()} {diagnostico.GetProperty("certeza").GetString()}");
        var evolucion = contenido.GetProperty("notaEvolucion");
        var acciones = contenido.GetProperty("accionesPreventivas").EnumerateArray().Select(accion => accion.GetProperty("tipo").GetString()).ToList();
        return string.Join(" · ",
            nota.GetProperty("moduloOrigen").GetString(),
            nota.GetProperty("folioReferencia").GetString(),
            nota.GetProperty("tipoDocumento").GetString(),
            nota.GetProperty("tipoNota").GetString(),
            nota.GetProperty("fechaHora").GetString(),
            contenido.GetProperty("fechaInicio").GetString(),
            contenido.GetProperty("tipoConsulta").GetString(),
            contenido.GetProperty("especialidad").GetString(),
            contenido.GetProperty("motivoConsulta").GetString(),
            $"TA {signos.GetProperty("tensionArterialSistolica").GetInt32()}/{signos.GetProperty("tensionArterialDiastolica").GetInt32()}",
            string.Join(", ", diagnosticos),
            evolucion.ValueKind == JsonValueKind.Null ? "sin nota" : evolucion.GetProperty("respuestaTratamiento").GetString(),
            acciones.Count == 0 ? "sin acciones" : string.Join(", ", acciones),
            contenido.GetProperty("planManejo").GetString(),
            ResumirReceta(contenido.GetProperty("receta")),
            ResumirEstudios(contenido.GetProperty("estudiosSolicitados")),
            ResumirReferencias(contenido.GetProperty("referencias")));
    }

    /// <summary>"folio DESTINO motivo" de cada referencia de la nota, separadas por "; ", o "sin referencias".</summary>
    private static string ResumirReferencias(JsonElement referencias) => referencias.GetArrayLength() == 0
        ? "sin referencias"
        : string.Join("; ", referencias.EnumerateArray().Select(referencia =>
            $"{referencia.GetProperty("folioSolicitud").GetString()} {referencia.GetProperty("servicioDestino").GetString()} " +
            referencia.GetProperty("motivo").GetString()));

    /// <summary>"folio TIPO región" de cada estudio de la nota, separados por "; ", o "sin estudios".</summary>
    private static string ResumirEstudios(JsonElement estudios) => estudios.GetArrayLength() == 0
        ? "sin estudios"
        : string.Join("; ", estudios.EnumerateArray().Select(estudio =>
            $"{estudio.GetProperty("folioSolicitud").GetString()} {estudio.GetProperty("tipoEstudio").GetString()} " +
            estudio.GetProperty("regionAnatomica").GetString()));

    /// <summary>"folio: partidas" de la receta de la nota, cada partida como "clave dosis VÍA frecuencia Nd xN", o "sin receta".</summary>
    private static string ResumirReceta(JsonElement receta) => receta.ValueKind == JsonValueKind.Null
        ? "sin receta"
        : $"{receta.GetProperty("folio").GetString()}: " + string.Join("; ", receta.GetProperty("partidas").EnumerateArray().Select(partida =>
            $"{partida.GetProperty("claveCuadroBasico").GetString()} {partida.GetProperty("dosis").GetString()} " +
            $"{partida.GetProperty("viaAdministracion").GetString()} {partida.GetProperty("frecuencia").GetString()} " +
            $"{partida.GetProperty("duracionDias").GetInt32()}d x{partida.GetProperty("cantidad").GetInt32()}"));
}
