using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using E = ConsultaExterna.Api.Test.BaseDatos.EstudioPrueba;
using I = ConsultaExterna.Api.Test.Helpers.ImagenologiaFalso;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class EstudiosControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoEstudio;

    /// <summary>En los resultados esperados, el folio que Imagenología dio al estudio solicitado.</summary>
    private const string Folio = "{folio}";

    private const string Solicitada = " · 2026-12-10T15:00:00Z";
    private const string Sin = "sin estudios";
    private const string NoEnviada = "no enviada";
    private const string Torax = "RADIOGRAFIA|Tórax|Tos persistente de tres semanas|PREFERENTE";

    /// <summary>
    /// CU-14 · Solicitar estudio de imagen. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La
    /// consulta se indica por la hora de su cita con el médico del estudio (<see cref="EstudioPrueba"/>),
    /// o es la de otro médico, o no existe. El estudio llega como "tipo|región|justificación|prioridad",
    /// y un campo vacío no se envía; la región decide qué responde Imagenología
    /// (<see cref="ImagenologiaFalso"/>). Se revisan la respuesta, los estudios guardados de la consulta
    /// y la solicitud que recibió Imagenología: los rechazos no guardan nada, y los que ocurren antes
    /// del envío no la envían.
    /// </summary>
    [Theory]
    [InlineData(Medico, E.Completa, Torax, HttpStatusCode.Created, Folio,
        "Radiografia · Tórax · Tos persistente de tres semanas · Preferente · " + Folio + Solicitada,
        "RADIOGRAFIA · URGENTE · Tos persistente de tres semanas")]
    [InlineData(Medico, E.ConEstudio, "TOMOGRAFIA| Cráneo | Cefalea con déficit focal |ORDINARIA", HttpStatusCode.Created, Folio,
        E.EstudioSembrado + "; Tomografia · Cráneo · Cefalea con déficit focal · Ordinaria · " + Folio + Solicitada,
        "TOMOGRAFIA · NORMAL · Cefalea con déficit focal")]
    [InlineData(Medico, E.Validacion, "MASTOGRAFIA|Mama izquierda|Nódulo palpable|ORDINARIA", HttpStatusCode.BadRequest,
        "El campo tipoEstudio no tiene un valor permitido.", Sin, NoEnviada)]
    [InlineData(Medico, E.Validacion, "ULTRASONIDO|Cuello|Nódulo tiroideo|URGENTE", HttpStatusCode.BadRequest,
        "El campo prioridad no tiene un valor permitido.", Sin, NoEnviada)]
    [InlineData(Medico, E.Validacion, "RESONANCIA| |Lumbalgia crónica|ORDINARIA", HttpStatusCode.BadRequest,
        "El campo regionAnatomica es obligatorio.", Sin, NoEnviada)]
    [InlineData(Medico, E.Validacion, "RESONANCIA|Columna lumbar||ORDINARIA", HttpStatusCode.BadRequest,
        "El campo justificacionClinica es obligatorio.", Sin, NoEnviada)]
    [InlineData(Medico, E.Validacion, "|Hombro derecho|Dolor al elevar el brazo|", HttpStatusCode.BadRequest,
        "El campo prioridad es obligatorio. El campo tipoEstudio es obligatorio.", Sin, NoEnviada)]
    [InlineData(Medico, E.Rechazada, "TOMOGRAFIA|" + I.RegionRechazada + "|Sospecha de masa|PREFERENTE", HttpStatusCode.BadRequest,
        "Imagenología rechazó la solicitud: " + I.MotivoEquipo, Sin,
        "TOMOGRAFIA · URGENTE · Sospecha de masa")]
    [InlineData(Medico, E.Fallas, "RADIOGRAFIA|" + I.FallaConError + "|Fractura|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.ImagenologiaNoDisponible, Sin, "RADIOGRAFIA · NORMAL · Fractura")]
    [InlineData(Medico, E.Fallas, "RADIOGRAFIA|" + I.FallaSinConexion + "|Fractura|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.ImagenologiaNoDisponible, Sin, "RADIOGRAFIA · NORMAL · Fractura")]
    [InlineData(Medico, E.Fallas, "RADIOGRAFIA|" + I.FallaLenta + "|Fractura|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.ImagenologiaNoDisponible, Sin, "RADIOGRAFIA · NORMAL · Fractura")]
    [InlineData(Medico, E.Fallas, "RADIOGRAFIA|" + I.FallaInvalida + "|Fractura|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.ImagenologiaNoDisponible, Sin, "RADIOGRAFIA · NORMAL · Fractura")]
    [InlineData(Medico, E.Fallas, "RADIOGRAFIA|" + I.FallaNula + "|Fractura|ORDINARIA", HttpStatusCode.ServiceUnavailable,
        MensajesError.ImagenologiaNoDisponible, Sin, "RADIOGRAFIA · NORMAL · Fractura")]
    [InlineData(Medico, E.Cerrada, "RADIOGRAFIA|Rodilla izquierda|Gonalgia|ORDINARIA", HttpStatusCode.BadRequest,
        MensajesError.ConsultaCerrada, Sin, NoEnviada)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, "RADIOGRAFIA|Tobillo derecho|Esguince|ORDINARIA", HttpStatusCode.BadRequest,
        MensajesError.ConsultaDeOtroMedico, Sin, NoEnviada)]
    [InlineData(Medico, ClavesConsulta.Inexistente, "RADIOGRAFIA|Codo derecho|Trauma directo|ORDINARIA", HttpStatusCode.NotFound,
        MensajesError.ConsultaNoEncontrada, Sin, NoEnviada)]
    [InlineData(UsuariosPrueba.RecepcionEstudio, E.Validacion, "RADIOGRAFIA|Muñeca izquierda|Caída|ORDINARIA", HttpStatusCode.Forbidden,
        MensajesError.SinPermiso, Sin, NoEnviada)]
    public async Task SolicitarEstudio(
        string usuario,
        string consulta,
        string estudio,
        HttpStatusCode codigo,
        string respuestaEsperada,
        string guardados,
        string enviada)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDelEstudio, consulta);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Estudios(claveConsulta), Cuerpo(estudio));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        var (resumen, clave) = Resumir(json, claveConsulta);
        var folio = clave is null ? Folio : I.Folio(clave.Value);
        Assert.Equal(respuestaEsperada.Replace(Folio, folio), resumen);
        Assert.Equal(guardados.Replace(Folio, folio), await ConsultasPrueba.EstudiosAsync(fabrica.CadenaConexion, claveConsulta));
        Assert.Equal(enviada, ResumirEnviada(estudio.Split('|')[1].Trim(), clave));
    }

    /// <summary>Solicitar estudios no responde sin token.</summary>
    [Theory]
    [InlineData("019b0a3c-0000-7000-8000-000000000000")]
    public async Task SolicitarEstudio_SinToken_Regresa401(string claveConsulta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.PostJsonAsync(Rutas.Estudios(Guid.Parse(claveConsulta)), Cuerpo(Torax));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>El cuerpo con los campos de "tipo|región|justificación|prioridad"; los vacíos no se envían.</summary>
    private static Dictionary<string, object> Cuerpo(string estudio)
    {
        var campos = estudio.Split('|');
        return new List<string> { "tipoEstudio", "regionAnatomica", "justificacionClinica", "prioridad" }
            .Zip(campos)
            .Where(campo => campo.Second.Length > 0)
            .ToDictionary(campo => campo.First, campo => (object)campo.Second);
    }

    /// <summary>El folio del estudio solicitado en la consulta pedida y su clave, o los errores sin clave.</summary>
    private static (string Resumen, Guid? Clave) Resumir(JsonDocument json, Guid claveConsulta)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return (string.Join(" ", errores.EnumerateArray().Select(error => error.GetString())), null);
        }

        var estudio = ApiCliente.Atributos(json);
        Assert.Equal(claveConsulta, estudio.GetProperty("claveConsulta").GetGuid());
        return (estudio.GetProperty("folioImagenologia").GetString()!, estudio.GetProperty("clave").GetGuid());
    }

    /// <summary>
    /// "ESTUDIO · PRIORIDAD · justificación" de la solicitud que recibió Imagenología con esa región, o
    /// "no enviada". Revisa además el módulo de origen, el paciente, que haya médico, que las
    /// indicaciones lleven la región, la justificación, el médico y su cédula, y que la clave de origen
    /// sea la que respondió la API y también el folio de referencia.
    /// </summary>
    private static string ResumirEnviada(string region, Guid? clave)
    {
        if (I.Solicitud(region) is not { } solicitud)
        {
            return NoEnviada;
        }

        var claveOrigen = solicitud.GetProperty("claveOrigen").GetGuid();
        Assert.Equal(ModuloHospital.Codigo, solicitud.GetProperty("moduloOrigen").GetString());
        Assert.Equal(Guid.Parse(PacientesPrueba.ClaveEstudio), solicitud.GetProperty("pacienteUuid").GetGuid());
        Assert.NotEqual(Guid.Empty, solicitud.GetProperty("medicoSolicitanteUuid").GetGuid());
        Assert.Equal(claveOrigen.ToString(), solicitud.GetProperty("folioReferencia").GetString());
        Assert.True(clave is null || clave == claveOrigen);
        var indicaciones = solicitud.GetProperty("indicaciones").GetString()!;
        var inicio = region + ": ";
        var fin = $". Solicita {UsuariosPrueba.MedicoDelEstudio}, cédula {UsuariosPrueba.CedulaMedicoEstudio}.";
        Assert.StartsWith(inicio, indicaciones);
        Assert.EndsWith(fin, indicaciones);
        return string.Join(" · ",
            solicitud.GetProperty("estudio").GetString(),
            solicitud.GetProperty("prioridad").GetString(),
            indicaciones[inicio.Length..^fin.Length]);
    }
}
