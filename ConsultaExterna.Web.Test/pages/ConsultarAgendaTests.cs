using System.Net;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Agenda;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ConsultarAgendaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Sara = UsuariosPrueba.MedicoAgendaDia;

    /// <summary>
    /// CU-08 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La médica de la
    /// agenda tiene hoy una cita atendida, una en consulta, una en espera, una agendada y una
    /// cancelada, y otra agendada el 2026-12-18. Sin fecha la página abre con la de hoy; las llegadas
    /// se muestran en hora local y las canceladas no aparecen. Solo la cita en espera ofrece iniciar su
    /// consulta (CU-09), y solo la cita en consulta, con su consulta abierta, ofrece registrar
    /// diagnósticos (CU-10) y acciones preventivas (CU-12) y, por ser subsecuente, la nota de evolución
    /// (CU-11) y cerrar la consulta (CU-19); la atendida tiene su consulta subsecuente cerrada, con su
    /// hoja de indicaciones (CU-20). Toda cita abre el historial de su
    /// paciente (CU-13). Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Sara, null,
        "08:00 a 08:30 · Ana Ruiz Soto · Consultorio 4 · Atendida · 07:55 · Historial Hoja de indicaciones; " +
        "08:30 a 09:00 · Beto Lara Gil · Consultorio 4 · En consulta · 08:25 · Historial Registrar diagnóstico Acción preventiva Nota de evolución Emitir receta Solicitar estudio Referir paciente Cerrar consulta; " +
        "09:00 a 09:30 · Carla Mena Paz · Consultorio 4 · En espera · 08:50 · Historial Iniciar consulta; " +
        "09:30 a 10:00 · Darío Vega Ruiz · Consultorio 4 · Agendada · " + AgendaModel.SinLlegada + " · Historial", "")]
    [InlineData(Sara, "2026-12-18", "08:00 a 08:30 · Fabio Cruz Leal · Consultorio 4 · Agendada · " + AgendaModel.SinLlegada + " · Historial", "")]
    [InlineData(Sara, "2026-12-11", "", AgendaModel.SinCitas)]
    public async Task ConsultarAgenda(string usuario, string? fecha, string filas, string mensajes)
    {
        var hoy = HorariosPrueba.FechaDisponibilidad;
        var antes = await ConsultasPrueba.ContarCitasAsync(fabrica.CadenaConexion, hoy);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(
            fecha is null ? RutasWeb.Agenda : QueryHelpers.AddQueryString(RutasWeb.Agenda, "Fecha", fecha));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(filas, ClienteWeb.Filas(html));
        Assert.Equal(mensajes, ClienteWeb.Mensajes(html));
        Assert.Equal(antes, await ConsultasPrueba.ContarCitasAsync(fabrica.CadenaConexion, hoy));
    }

    /// <summary>La agenda es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebAgenda, RutasWeb.Agenda)]
    public async Task ConsultarAgenda_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }
}
