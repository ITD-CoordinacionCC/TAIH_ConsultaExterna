using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Services;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using Microsoft.AspNetCore.SignalR.Client;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ConsultarDisponibilidadTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Recepcion = UsuariosPrueba.RecepcionWebDisponibilidad;
    private const string Trauma = "Traumatología y Ortopedia";
    private static readonly TimeSpan EsperaMaxima = TimeSpan.FromSeconds(10);

    /// <summary>
    /// CU-02 desde la página. El reloj marca el 2026-12-10 a las 09:00 en Durango: los espacios de
    /// 08:00 a 09:00 ya pasaron y el de 09:30 está ocupado. Al abrirla sin filtros no muestra errores.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, Trauma + "|2026-12-10|",
        "10:00 a 10:30 · Pablo Ríos Luna · Consultorio 6; 10:30 a 11:00 · Pablo Ríos Luna · Consultorio 6; " +
        "11:00 a 12:00 · Nora Gil Ochoa · Consultorio 7", "")]
    [InlineData(Recepcion, Trauma + "|2026-12-10|Nora Gil Ochoa", "11:00 a 12:00 · Nora Gil Ochoa · Consultorio 7", "")]
    [InlineData(Recepcion, "Pediatría|2026-12-10|", "", "No hay espacios libres para esa especialidad y fecha.")]
    [InlineData(Recepcion, "Especialidad inexistente|2026-12-10|", "", "No hay espacios libres para esa especialidad y fecha.")]
    [InlineData(Recepcion, "|2026-12-10|", "", "Elige la especialidad.")]
    [InlineData(Recepcion, Trauma + "||", "", "Captura la fecha.")]
    [InlineData(Recepcion, "||", "", "")]
    public async Task ConsultarDisponibilidad(string usuario, string consulta, string filas, string mensajes)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);
        var antes = await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, HorariosPrueba.FechaDisponibilidad);

        using var respuesta = await cliente.ConsultarDisponibilidadAsync(ConsultaDisponibilidad.Desde(consulta));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(filas, ClienteWeb.Filas(html));
        Assert.Equal(mensajes, ClienteWeb.Mensajes(html));
        Assert.Equal(antes, await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, HorariosPrueba.FechaDisponibilidad));
    }

    /// <summary>La página y su socket son solo de recepción.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.JefeWebDisponibilidad, RutasWeb.ConsultarDisponibilidad)]
    [InlineData(UsuariosPrueba.JefeWebDisponibilidad, RutasWeb.NegociarHub)]
    public async Task ConsultarDisponibilidad_SinRolDeRecepcion_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    /// <summary>
    /// La página escucha el socket por el proxy de la Web, que agrega el token de la sesión: cuando el
    /// jefe programa un horario, la recepción recibe los espacios nuevos sin ver nunca el token.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebSocket, UsuariosPrueba.JefeWebSocket,
        "Lucía Mora Díaz|Consultorio 5|2026-12-22|09:00|10:00|30", "Medicina General · 2026-12-22 · 09:00:00, 09:30:00")]
    public async Task ProgramarHorario_LaPaginaRecibeLosEspaciosNuevosPorElProxy(
        string recepcion, string jefe, string horario, string esperado)
    {
        var cookies = new CookieContainer();
        using var sesion = await new ClienteWeb(fabrica.CrearCliente(cookies)).IniciarSesionAsync(recepcion, UsuariosPrueba.Contrasena);
        var recibido = new TaskCompletionSource<List<JsonElement>>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var conexion = fabrica.ConectarHub(cookies);
        conexion.On<List<JsonElement>>(MensajesSocket.DisponibilidadAgendaCambiada, espacios => recibido.TrySetResult(espacios));
        await conexion.StartAsync();

        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesionJefe = await cliente.IniciarSesionAsync(jefe, UsuariosPrueba.Contrasena);
        using var respuesta = await cliente.ProgramarHorarioAsync(SolicitudHorario.Desde(horario));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        var espacios = await recibido.Task.WaitAsync(EsperaMaxima);
        var especialidades = espacios.Select(espacio => espacio.GetProperty("especialidad").GetString()).Distinct();
        var fechas = espacios.Select(espacio => espacio.GetProperty("fecha").GetString()).Distinct();
        var horas = espacios.Select(espacio => espacio.GetProperty("hora").GetString());
        Assert.Equal(esperado, $"{string.Join(", ", especialidades)} · {string.Join(", ", fechas)} · {string.Join(", ", horas)}");
    }
}
