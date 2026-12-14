using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class SolicitudesCitaControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Servicio = UsuariosPrueba.ServicioSolicitudes;
    private const string Recepcion = UsuariosPrueba.RecepcionSolicitudes;
    private const string Vigente = PacientesPrueba.ClaveVigente;
    private const string Interna = "Medicina Interna";
    private const string Fecha = "2026-12-23";
    private const string Motivo = SolicitudesPrueba.Motivo;
    private const string Rafael = UsuariosPrueba.MedicoDeLasSolicitudes + "|2026-12-23|";
    private const string Pendiente = " · " + Interna + " · " + Fecha + " · " + Motivo + " · pendiente";

    /// <summary>
    /// REC-003 · Piso Hospitalario manda una solicitud de cita con su cuenta de servicio. Hoy es
    /// 2026-12-10 en Durango. La solicitud nueva recibe el primer folio de la secuencia. Al final se
    /// revisa qué quedó guardado con ese folio de referencia: los rechazos no guardan nada, y el
    /// duplicado deja la solicitud sembrada como estaba.
    /// </summary>
    [Theory]
    [InlineData(Servicio, "HOS-CE-2026-000001", Vigente, " Medicina Interna ", Fecha, Motivo, HttpStatusCode.Created,
        "CE-SC-2026-000001 SOLICITADA -", "CE-SC-2026-000001 · " + Vigente + Pendiente)]
    [InlineData(Servicio, "HOS-CE-2026-000002", Vigente, "Dermatología", Fecha, Motivo, HttpStatusCode.BadRequest,
        MensajesError.EspecialidadNoEnCatalogo, "sin solicitud")]
    [InlineData(Servicio, "HOS-CE-2026-000003", Vigente, Interna, "2026-12-09", Motivo, HttpStatusCode.BadRequest,
        MensajesError.FechaSugeridaPasada, "sin solicitud")]
    [InlineData(Servicio, SolicitudesPrueba.Programada, Vigente, Interna, Fecha, "Otra", HttpStatusCode.Conflict,
        MensajesError.SolicitudCitaDuplicada, SolicitudesPrueba.FolioProgramada + " · " + Vigente + " · " + Interna + " · " + Fecha + " · " + Motivo + " · 08:00")]
    [InlineData(Servicio, "HOS-CE-2026-000004", "", Interna, Fecha, Motivo, HttpStatusCode.BadRequest,
        "El campo pacienteUuid es obligatorio.", "sin solicitud")]
    [InlineData(Servicio, "HOS-CE-2026-000005", Vigente, Interna, Fecha, "#201", HttpStatusCode.BadRequest,
        "El campo motivo admite como máximo 200 caracteres.", "sin solicitud")]
    [InlineData(Servicio, SolicitudCitaExterna.SinData, Vigente, Interna, Fecha, Motivo, HttpStatusCode.BadRequest,
        "El campo data es obligatorio.", "sin solicitud")]
    [InlineData(Recepcion, "HOS-CE-2026-000006", Vigente, Interna, Fecha, Motivo, HttpStatusCode.Forbidden,
        MensajesError.SinPermiso, "sin solicitud")]
    public async Task RecibirSolicitudCita(
        string usuario, string referencia, string paciente, string especialidad, string fecha, string motivo,
        HttpStatusCode codigo, string resultado, string guardada)
    {
        var solicitud = new SolicitudCitaExterna(referencia, paciente, especialidad, fecha, motivo);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.SolicitudesCitaExterna, solicitud.Cuerpo());

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, SolicitudCitaExterna.Resumir(json));
        Assert.Equal(guardada, await SolicitudesPrueba.GuardadaAsync(fabrica.CadenaConexion, SolicitudesPrueba.ModuloOrigen, referencia));
    }

    /// <summary>
    /// REC-003 · Piso Hospitalario consulta su solicitud por folio. La programada regresa la fecha y la
    /// hora locales de su cita; la que tenía una cita cancelada vuelve a estar solicitada.
    /// </summary>
    [Theory]
    [InlineData(Servicio, SolicitudesPrueba.FolioProgramada, HttpStatusCode.OK, SolicitudesPrueba.FolioProgramada + " PROGRAMADA 2026-12-23T08:00:00")]
    [InlineData(Servicio, SolicitudesPrueba.FolioConCitaCancelada, HttpStatusCode.OK, SolicitudesPrueba.FolioConCitaCancelada + " SOLICITADA -")]
    [InlineData(Servicio, "CE-SC-2026-999999", HttpStatusCode.NotFound, MensajesError.SolicitudCitaNoEncontrada)]
    [InlineData(Recepcion, SolicitudesPrueba.FolioProgramada, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ConsultarSolicitudCita(string usuario, string folio, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.SolicitudCitaExterna(folio));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, SolicitudCitaExterna.Resumir(json));
    }

    /// <summary>
    /// REC-003 · Recepción ve las solicitudes pendientes, por fecha sugerida. Se revisan las sembradas
    /// que ninguna otra prueba agenda: la que tiene su cita cancelada y la de Pediatría aparecen, y la
    /// programada no.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, HttpStatusCode.OK,
        SolicitudesPrueba.FolioConCitaCancelada + " HOS HOS-CANCELADA " + Vigente + " Medicina Interna 2026-12-23 " + Motivo + "; " +
        "CE-SC-2026-900007 HOS HOS-PEDIATRIA " + Vigente + " Pediatría 2026-12-23 " + Motivo)]
    [InlineData(UsuariosPrueba.MedicoSinPermisoCitas, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ListarSolicitudesPendientes(string usuario, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.SolicitudesCita);

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, ResumirPendientes(json));
    }

    /// <summary>
    /// REC-003 con el CU-04 · Recepción agenda la cita que atiende una solicitud. El médico de las
    /// solicitudes es de Medicina Interna y atiende el 2026-12-23. Al final se revisan el espacio y la
    /// solicitud: los rechazos no guardan la cita, no ocupan el espacio y dejan la solicitud como estaba.
    /// </summary>
    [Theory]
    [InlineData(SolicitudesPrueba.PorAgendar, Vigente, Rafael + "09:00", HttpStatusCode.Created,
        "2026-12-23 09:00:00-09:30:00 Rafael Ochoa Bravo Consultorio 6", "1 citas · ocupado", "09:00")]
    [InlineData(SolicitudesPrueba.Inexistente, Vigente, Rafael + "10:00", HttpStatusCode.NotFound,
        MensajesError.SolicitudCitaNoEncontrada, "0 citas · libre", "sin solicitud")]
    [InlineData(SolicitudesPrueba.Programada, Vigente, Rafael + "10:00", HttpStatusCode.Conflict,
        MensajesError.SolicitudCitaProgramada, "0 citas · libre", "08:00")]
    [InlineData(SolicitudesPrueba.DeOtroPaciente, Vigente, Rafael + "10:00", HttpStatusCode.BadRequest,
        MensajesError.SolicitudCitaNoCorresponde, "0 citas · libre", "pendiente")]
    [InlineData(SolicitudesPrueba.DePediatria, Vigente, Rafael + "10:00", HttpStatusCode.BadRequest,
        MensajesError.SolicitudCitaNoCorresponde, "0 citas · libre", "pendiente")]
    public async Task AgendarCitaDeSolicitud(
        string referencia, string paciente, string espacio, HttpStatusCode codigo, string resultado, string estadoEspacio, string citaSolicitud)
    {
        var claveEspacio = (await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, espacio))!.Value;
        var claveSolicitud = await SolicitudesPrueba.ClaveAsync(fabrica.CadenaConexion, referencia);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(Recepcion);

        using var respuesta = await cliente.PostJsonAsync(
            Rutas.Citas, new { clavePaciente = Guid.Parse(paciente), claveEspacio, motivo = Motivo, claveSolicitud });

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, SolicitudCita.Resumir(json));
        Assert.Equal(estadoEspacio, await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, claveEspacio));
        Assert.Equal(citaSolicitud, CitaDe(await SolicitudesPrueba.GuardadaAsync(fabrica.CadenaConexion, SolicitudesPrueba.ModuloOrigen, referencia)));
    }

    /// <summary>Ningún endpoint de las solicitudes de cita responde sin token.</summary>
    [Theory]
    [InlineData("POST", Rutas.SolicitudesCitaExterna)]
    [InlineData("GET", Rutas.SolicitudesCitaExterna + "/" + SolicitudesPrueba.FolioProgramada)]
    [InlineData("GET", Rutas.SolicitudesCita)]
    public async Task SolicitudesCita_SinToken_Regresa401(string metodo, string ruta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = metodo == "GET" ? await cliente.GetAsync(ruta) : await cliente.PostJsonAsync(ruta, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>La hora de la cita de la solicitud guardada ("pendiente" si no tiene), o "sin solicitud".</summary>
    private static string CitaDe(string guardada) => guardada.Split(" · ")[^1];

    /// <summary>
    /// "folio módulo referencia paciente especialidad fecha motivo" de las solicitudes sembradas que no
    /// agenda ninguna prueba, separadas por "; ", o los errores.
    /// </summary>
    private static string ResumirPendientes(JsonDocument json)
    {
        if (json.RootElement.TryGetProperty("errors", out _))
        {
            return SolicitudCitaExterna.Resumir(json);
        }

        var revisadas = new List<string> { SolicitudesPrueba.Programada, SolicitudesPrueba.ConCitaCancelada, SolicitudesPrueba.DePediatria };
        return string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray()
            .Select(recurso =>
            {
                Assert.Equal(TiposRecurso.SolicitudCita, recurso.GetProperty("type").GetString());
                return recurso.GetProperty("attributes");
            })
            .Where(solicitud => revisadas.Contains(solicitud.GetProperty("folioReferencia").GetString()!))
            .Select(solicitud =>
                $"{solicitud.GetProperty("folio").GetString()} {solicitud.GetProperty("moduloOrigen").GetString()} " +
                $"{solicitud.GetProperty("folioReferencia").GetString()} {solicitud.GetProperty("clavePaciente").GetString()} " +
                $"{solicitud.GetProperty("especialidad").GetProperty("nombre").GetString()} " +
                $"{solicitud.GetProperty("fechaSugerida").GetString()} {solicitud.GetProperty("motivo").GetString()}"));
    }
}
