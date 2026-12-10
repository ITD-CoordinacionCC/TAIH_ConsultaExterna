using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using F = ConsultaExterna.Api.Test.Helpers.FarmaciaFalso;
using R = ConsultaExterna.Api.Test.BaseDatos.RecetaPrueba;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class RecetaControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoReceta;

    /// <summary>En los resultados esperados, el folio de la receta de la consulta.</summary>
    private const string Folio = "{folio}";

    private const string Metformina = F.ClaveMetformina + "|850 mg|ORAL|12|30|2";
    private const string Paracetamol = F.ClaveParacetamol + "| 500 mg |ORAL|8|5|1";
    private const string Seis = Metformina + ";" + Metformina + ";" + Metformina + ";" + Metformina + ";" + Metformina + ";" + Metformina;
    private const string Emitida = " · 2026-12-10T15:00:00Z · ";
    private const string Enviada = "ORDINARIA · False · 2026-12-10T09:00:00 · ";
    private const string MetforminaGuardada = F.ClaveMetformina + " 850 mg Oral c/12h 30d x2";
    private const string MetforminaEnviada = F.ClaveMetformina + " 850 mg ORAL c/12h 30d x2";
    private const string Sin = "sin receta";
    private const string NoEnviada = "no enviada";

    /// <summary>
    /// CU-17 · Emitir receta. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La consulta se
    /// indica por la hora de su cita con el médico de la receta (<see cref="RecetaPrueba"/>), o es la de
    /// otro médico, o no existe. Las partidas llegan como "clave|dosis|vía|frecuencia|duración|cantidad"
    /// separadas por ";" (nulo: sin el campo partidas); la clave de la primera decide qué responde
    /// Farmacia (<see cref="FarmaciaFalso"/>). El folio de la receta es el de la nota con el tipo REC. Se
    /// revisan la respuesta, la receta guardada y la receta que recibió Farmacia: los rechazos no
    /// guardan nada, y los que ocurren antes del envío no la envían.
    /// </summary>
    [Theory]
    [InlineData(Medico, R.Completa, Metformina + ";" + Paracetamol, HttpStatusCode.Created,
        Folio + " " + F.PrefijoFolio + Folio + " LISTA_PARA_RECOGER",
        Folio + " · " + F.PrefijoFolio + Folio + " · ListaParaRecoger" + Emitida + MetforminaGuardada + "; " + F.ClaveParacetamol + " 500 mg Oral c/8h 5d x1",
        Enviada + MetforminaEnviada + "; " + F.ClaveParacetamol + " 500 mg ORAL c/8h 5d x1")]
    [InlineData(Medico, R.ConVale, F.ClaveConVale + "|1 g|INTRAMUSCULAR|24|3|1", HttpStatusCode.Created,
        Folio + " " + F.PrefijoFolio + Folio + " PARCIAL_CON_VALE",
        Folio + " · " + F.PrefijoFolio + Folio + " · ParcialConVale" + Emitida + F.ClaveConVale + " 1 g Intramuscular c/24h 3d x1",
        Enviada + F.ClaveConVale + " 1 g INTRAMUSCULAR c/24h 3d x1")]
    [InlineData(Medico, R.ConReceta, Metformina, HttpStatusCode.Conflict, MensajesError.RecetaDuplicada,
        R.FolioConReceta + " · " + R.FolioFarmaciaSembrado + " · ListaParaRecoger · 2026-12-10T14:57:00Z · " + R.PartidasSembradas, NoEnviada)]
    [InlineData(Medico, R.Validacion, "", HttpStatusCode.BadRequest, "El campo partidas debe tener entre 1 y 5 elementos.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, Seis, HttpStatusCode.BadRequest, "El campo partidas debe tener entre 1 y 5 elementos.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, null, HttpStatusCode.BadRequest, "El campo partidas es obligatorio.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, F.ClaveMetformina + "|850 mg|ORAL|25|30|2", HttpStatusCode.BadRequest,
        "El campo frecuenciaHoras debe estar entre 1 y 24.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, F.ClaveMetformina + "|850 mg|ORAL|12|0|2", HttpStatusCode.BadRequest,
        "El campo duracionDias debe estar entre 1 y 365.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, F.ClaveMetformina + "|850 mg|ORAL|12|30|100", HttpStatusCode.BadRequest,
        "El campo cantidad debe estar entre 1 y 99.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, F.ClaveMetformina + "|850 mg|BUCAL|12|30|2", HttpStatusCode.BadRequest,
        "El campo viaAdministracion no tiene un valor permitido.", Sin, NoEnviada)]
    [InlineData(Medico, R.Validacion, F.ClaveMetformina + "| |ORAL|12|30|2", HttpStatusCode.BadRequest, "El campo dosis es obligatorio.", Sin, NoEnviada)]
    [InlineData(Medico, R.Rechazada, F.ClaveRechazada + "|850 mg|ORAL|12|30|2", HttpStatusCode.BadRequest,
        "Farmacia rechazó la receta: " + F.MotivoDosis + "; " + F.MotivoCantidad, Sin, Enviada + F.ClaveRechazada + " 850 mg ORAL c/12h 30d x2")]
    [InlineData(Medico, R.ClaveNoExiste, F.ClaveInexistente + "|850 mg|ORAL|12|30|2", HttpStatusCode.BadRequest,
        "Farmacia rechazó la receta: " + F.MotivoInexistente, Sin, Enviada + F.ClaveInexistente + " 850 mg ORAL c/12h 30d x2")]
    [InlineData(Medico, R.Fallas, F.FallaRecetaConError + "|1|ORAL|8|1|1", HttpStatusCode.ServiceUnavailable,
        MensajesError.FarmaciaNoDisponible, Sin, Enviada + F.FallaRecetaConError + " 1 ORAL c/8h 1d x1")]
    [InlineData(Medico, R.Fallas, F.FallaRecetaSinConexion + "|1|ORAL|8|1|1", HttpStatusCode.ServiceUnavailable,
        MensajesError.FarmaciaNoDisponible, Sin, Enviada + F.FallaRecetaSinConexion + " 1 ORAL c/8h 1d x1")]
    [InlineData(Medico, R.Fallas, F.FallaRecetaLenta + "|1|ORAL|8|1|1", HttpStatusCode.ServiceUnavailable,
        MensajesError.FarmaciaNoDisponible, Sin, Enviada + F.FallaRecetaLenta + " 1 ORAL c/8h 1d x1")]
    [InlineData(Medico, R.Fallas, F.FallaRecetaInvalida + "|1|ORAL|8|1|1", HttpStatusCode.ServiceUnavailable,
        MensajesError.FarmaciaNoDisponible, Sin, Enviada + F.FallaRecetaInvalida + " 1 ORAL c/8h 1d x1")]
    [InlineData(Medico, R.Fallas, F.FallaRecetaNula + "|1|ORAL|8|1|1", HttpStatusCode.ServiceUnavailable,
        MensajesError.FarmaciaNoDisponible, Sin, Enviada + F.FallaRecetaNula + " 1 ORAL c/8h 1d x1")]
    [InlineData(Medico, R.Cerrada, Metformina, HttpStatusCode.BadRequest, MensajesError.ConsultaCerrada, Sin, NoEnviada)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, Metformina, HttpStatusCode.BadRequest, MensajesError.ConsultaDeOtroMedico, Sin, NoEnviada)]
    [InlineData(Medico, ClavesConsulta.Inexistente, Metformina, HttpStatusCode.NotFound, MensajesError.ConsultaNoEncontrada, Sin, NoEnviada)]
    [InlineData(UsuariosPrueba.RecepcionReceta, R.Validacion, Metformina, HttpStatusCode.Forbidden, MensajesError.SinPermiso, Sin, NoEnviada)]
    public async Task EmitirReceta(
        string usuario,
        string consulta,
        string? partidas,
        HttpStatusCode codigo,
        string respuestaEsperada,
        string guardada,
        string enviada)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReceta, consulta);
        var folio = FolioReceta(await ConsultasPrueba.FolioNotaAsync(fabrica.CadenaConexion, claveConsulta));
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Receta(claveConsulta), Cuerpo(partidas));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(respuestaEsperada.Replace(Folio, folio), Resumir(json, claveConsulta));
        Assert.Equal(guardada.Replace(Folio, folio), await ConsultasPrueba.RecetaAsync(fabrica.CadenaConexion, claveConsulta));
        Assert.Equal(enviada, await ResumirEnviadaAsync(folio));
    }

    /// <summary>Emitir recetas no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task EmitirReceta_SinToken_Regresa401(string claveConsulta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.PostJsonAsync(Rutas.Receta(Guid.Parse(claveConsulta)), Cuerpo(Metformina));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>El folio de la receta de la consulta (el de su nota con el tipo REC), o vacío si la consulta no existe.</summary>
    public static string FolioReceta(string? folioNota) =>
        folioNota is null ? string.Empty : FoliosNota.Receta(folioNota);

    /// <summary>El cuerpo con las partidas "clave|dosis|vía|frecuencia|duración|cantidad" separadas por ";", o sin partidas si es nulo.</summary>
    public static Dictionary<string, object> Cuerpo(string? partidas) => partidas is null
        ? []
        : new Dictionary<string, object>
        {
            ["partidas"] = partidas.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(partida => partida.Split('|')).Select(campos => new
            {
                claveMedicamento = campos[0],
                dosis = campos[1],
                viaAdministracion = campos[2],
                frecuenciaHoras = int.Parse(campos[3]),
                duracionDias = int.Parse(campos[4]),
                cantidad = int.Parse(campos[5]),
            }).ToList(),
        };

    /// <summary>"folio folioFarmacia ESTADO" de la receta emitida en la consulta pedida, o los errores.</summary>
    private static string Resumir(JsonDocument json, Guid claveConsulta)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var receta = ApiCliente.Atributos(json);
        Assert.NotEqual(Guid.Empty, receta.GetProperty("clave").GetGuid());
        Assert.Equal(claveConsulta, receta.GetProperty("claveConsulta").GetGuid());
        return $"{receta.GetProperty("folio").GetString()} {receta.GetProperty("folioFarmacia").GetString()} {receta.GetProperty("estado").GetString()}";
    }

    /// <summary>
    /// "tipo · alergias validadas · emisión local · partidas" de la receta que recibió Farmacia con
    /// ese folio, o "no enviada". Revisa además el módulo, el paciente, el médico y su cédula.
    /// </summary>
    private async Task<string> ResumirEnviadaAsync(string folio)
    {
        if (F.Receta(folio) is not { } receta)
        {
            return NoEnviada;
        }

        Assert.Equal(ModuloHospital.Codigo, receta.GetProperty("moduloOrigen").GetString());
        Assert.Equal(Guid.Parse(PacientesPrueba.ClaveReceta), receta.GetProperty("pacienteUuid").GetGuid());
        Assert.Equal(
            await ConsultasPrueba.ClaveMedicoAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReceta),
            receta.GetProperty("medicoPersonalUuid").GetGuid());
        Assert.Equal(UsuariosPrueba.CedulaMedicoReceta, receta.GetProperty("cedulaMedico").GetString());
        var partidas = receta.GetProperty("partidas").EnumerateArray().Select(partida =>
            $"{partida.GetProperty("claveMedicamento").GetString()} {partida.GetProperty("dosis").GetString()} " +
            $"{partida.GetProperty("viaAdministracion").GetString()} c/{partida.GetProperty("frecuenciaHoras").GetInt32()}h " +
            $"{partida.GetProperty("duracionDias").GetInt32()}d x{partida.GetProperty("cantidadSolicitada").GetInt32()}");
        return string.Join(" · ",
            receta.GetProperty("tipoReceta").GetString(),
            receta.GetProperty("alergiasValidadasExpediente").GetBoolean(),
            receta.GetProperty("fechaEmision").GetString(),
            string.Join("; ", partidas));
    }
}
