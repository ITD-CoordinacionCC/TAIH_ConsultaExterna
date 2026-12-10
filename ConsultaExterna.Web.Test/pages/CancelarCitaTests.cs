using System.Globalization;
using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Citas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class CancelarCitaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Recepcion = UsuariosPrueba.RecepcionWebCancelar;
    private const string ConCitas = PacientesPrueba.CurpCancelacion;
    private const string Motivo = "El paciente ya no puede asistir";

    /// <summary>
    /// CU-06 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). El paciente de las
    /// cancelaciones tiene el 2026-12-16 citas agendadas a las 08:00 y 08:30 y una en espera a las 09:00;
    /// la página ofrece todas sus citas agendadas. La cita se indica por la hora de su espacio y se
    /// envía aunque la página no la ofrezca. Sin paciente o sin citas agendadas la página no ofrece el
    /// formulario y solo se revisa la búsqueda; sin CURP solo se abre la página. Al final se revisan la
    /// cita y su espacio: los rechazos no cancelan la cita ni liberan el espacio.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, ConCitas, "08:00", Motivo, CancelarModel.CitaCancelada,
        "Cancelada · " + Motivo + " · 2026-12-10T15:00:00Z · libre")]
    [InlineData(Recepcion, ConCitas, "09:00", Motivo, MensajesError.CitaNoAgendada, "EnEspera · - · - · ocupado")]
    [InlineData(Recepcion, ConCitas, "08:30", "", "Captura el motivo.", "Agendada · - · - · ocupado")]
    [InlineData(Recepcion, ConCitas, "", Motivo, "Elige la cita.", "")]
    [InlineData(Recepcion, PacientesPrueba.CurpSinVigencia, "", "", "El paciente no tiene citas agendadas.", "")]
    [InlineData(Recepcion, PacientesPrueba.CurpDesconocida, "", "", MensajesError.PacienteNoEncontrado, "")]
    [InlineData(Recepcion, "", "", "", "Captura la CURP.", "")]
    [InlineData(Recepcion, null, "", "", "", "")]
    public async Task CancelarCita(string usuario, string? curp, string hora, string motivo, string mensajes, string guardada)
    {
        var claveCita = await CitaAsync(hora);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.CancelarCitaAsync(curp, claveCita, motivo);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(guardada, claveCita is { } clave ? await ConsultasPrueba.CancelacionAsync(fabrica.CadenaConexion, clave) : string.Empty);
    }

    /// <summary>Cancelar citas es solo de recepción.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.JefeWebCancelar, RutasWeb.CancelarCita)]
    public async Task CancelarCita_SinRolDeRecepcion_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Recepcion, Motivo)]
    public async Task CancelarCita_SinTokenAntifalsificacion_Regresa400(string usuario, string motivo)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.CancelarCita, new Dictionary<string, string>
        {
            ["Curp"] = ConCitas,
            ["Entrada.ClaveCita"] = Guid.NewGuid().ToString(),
            ["Entrada.Motivo"] = motivo,
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    /// <summary>La clave de la cita del médico de las cancelaciones a esa hora, o nula si no se indica.</summary>
    private async Task<Guid?> CitaAsync(string hora)
    {
        if (hora.Length == 0)
        {
            return null;
        }

        var espacio = await ConsultasPrueba.ClaveEspacioAsync(
            fabrica.CadenaConexion,
            UsuariosPrueba.MedicoDeCancelaciones,
            HorariosPrueba.FechaCancelacion,
            TimeOnly.Parse(hora, CultureInfo.InvariantCulture));
        return await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacio);
    }
}
