using System.Globalization;
using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Citas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class AgendarSolicitudTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Recepcion = UsuariosPrueba.RecepcionWebSolicitudes;
    private const string Fecha = "2026-12-23";

    /// <summary>
    /// REC-003 desde la página. Recepción elige una solicitud pendiente de Piso Hospitalario y agenda su
    /// cita en un espacio de Medicina Interna. El médico de las solicitudes atiende el 2026-12-23 y su
    /// espacio de 08:00 ya está ocupado; el 2026-12-31 no hay espacios. Sin fecha se usa la sugerida. Si
    /// se envía otra solicitud, la programada, ya no está pendiente. Al final se revisa el espacio: los
    /// rechazos no guardan ninguna cita ni lo ocupan.
    /// </summary>
    [Theory]
    [InlineData(SolicitudesPrueba.PorAgendarWeb, "", Fecha, "11:30",
        "Cita agendada el 23/12/2026 de 11:30 a 12:00 con Rafael Ochoa Bravo en Consultorio 6.", "1 citas · ocupado")]
    [InlineData(SolicitudesPrueba.PorAgendar, "", "", "08:00", MensajesError.EspacioOcupado, "1 citas · ocupado")]
    [InlineData(SolicitudesPrueba.PorAgendar, "", Fecha, "", "Elige el espacio.", "")]
    [InlineData(SolicitudesPrueba.PorAgendar, SolicitudesPrueba.Programada, Fecha, "10:30", SolicitudesModel.NoPendiente, "0 citas · libre")]
    [InlineData(SolicitudesPrueba.PorAgendar, "", "2026-12-31", "", "No hay espacios libres para esa especialidad y fecha.", "")]
    public async Task AgendarSolicitud(string elegida, string enviada, string fecha, string hora, string mensajes, string estadoEspacio)
    {
        var claveSolicitud = await SolicitudesPrueba.ClaveAsync(fabrica.CadenaConexion, elegida);
        Guid? claveEspacio = hora.Length == 0
            ? null
            : await ConsultasPrueba.ClaveEspacioAsync(
                fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLasSolicitudes, HorariosPrueba.FechaSolicitudes,
                TimeOnly.Parse(hora, CultureInfo.InvariantCulture));
        var elegidos = new Dictionary<string, string> { ["Entrada.ClaveEspacio"] = claveEspacio?.ToString() ?? string.Empty };
        if (enviada.Length > 0)
        {
            elegidos["Clave"] = (await SolicitudesPrueba.ClaveAsync(fabrica.CadenaConexion, enviada)).ToString();
        }

        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(Recepcion, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.AgendarSolicitudAsync(claveSolicitud, fecha, elegidos);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(estadoEspacio, claveEspacio is { } clave
            ? await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, clave)
            : string.Empty);
    }

    /// <summary>
    /// REC-003 · Al abrir la página, recepción ve las solicitudes pendientes de otros módulos. Se revisan
    /// las sembradas que ninguna prueba agenda: la que tiene su cita cancelada y la de Pediatría aparecen,
    /// y la programada no.
    /// </summary>
    [Theory]
    [InlineData(Recepcion,
        SolicitudesPrueba.FolioConCitaCancelada + " · HOS HOS-CANCELADA · Medicina Interna · 23/12/2026 · " + SolicitudesPrueba.Motivo + " · " +
        PacientesPrueba.ClaveVigente + " · Agendar; CE-SC-2026-900007 · HOS HOS-PEDIATRIA · Pediatría · 23/12/2026 · " +
        SolicitudesPrueba.Motivo + " · " + PacientesPrueba.ClaveVigente + " · Agendar")]
    public async Task ListarSolicitudes(string usuario, string filas)
    {
        var revisadas = new List<string> { SolicitudesPrueba.Programada, SolicitudesPrueba.ConCitaCancelada, SolicitudesPrueba.DePediatria };
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(RutasWeb.SolicitudesCita);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var todas = ClienteWeb.Filas(await respuesta.Content.ReadAsStringAsync()).Split("; ");
        Assert.Equal(filas, string.Join("; ", todas.Where(fila => revisadas.Exists(referencia => fila.Contains($"HOS {referencia} ", StringComparison.Ordinal)))));
    }

    /// <summary>Las solicitudes de otros módulos son solo de recepción.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.JefeWebSolicitudes, RutasWeb.SolicitudesCita)]
    public async Task AgendarSolicitud_SinRolDeRecepcion_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Recepcion)]
    public async Task AgendarSolicitud_SinTokenAntifalsificacion_Regresa400(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.SolicitudesCita, new Dictionary<string, string>
        {
            ["Entrada.ClaveEspacio"] = Guid.NewGuid().ToString(),
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
