using System.Globalization;
using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Citas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class RegistrarLlegadaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Recepcion = UsuariosPrueba.RecepcionWebLlegada;
    private const string ConCitas = PacientesPrueba.CurpLlegada;

    /// <summary>
    /// CU-07 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). El paciente de las
    /// llegadas tiene hoy citas agendadas a las 08:00 y 08:30 y una en espera a las 09:00, y otra
    /// agendada el 2026-12-17; la página solo ofrece las agendadas de hoy. La cita se indica por la
    /// fecha y la hora de su espacio, y se envía aunque la página no la ofrezca. Sin paciente o sin
    /// citas de hoy la página no ofrece el formulario y solo se revisa la búsqueda; sin CURP solo se
    /// abre la página. Al final se revisa la cita: los rechazos no cambian su estado ni guardan la
    /// llegada.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, ConCitas, "2026-12-10|08:30", LlegadaModel.LlegadaRegistrada, "EnEspera · 2026-12-10T15:00:00Z")]
    [InlineData(Recepcion, ConCitas, "2026-12-10|09:00", MensajesError.CitaNoAgendada, "EnEspera · sin llegada")]
    [InlineData(Recepcion, ConCitas, "2026-12-17|08:00", MensajesError.CitaNoEsDeHoy, "Agendada · sin llegada")]
    [InlineData(Recepcion, ConCitas, "", "Elige la cita.", "")]
    [InlineData(Recepcion, PacientesPrueba.CurpSinVigencia, "", "El paciente no tiene citas agendadas para hoy.", "")]
    [InlineData(Recepcion, PacientesPrueba.CurpDesconocida, "", MensajesError.PacienteNoEncontrado, "")]
    [InlineData(Recepcion, "", "", "Captura la CURP.", "")]
    [InlineData(Recepcion, null, "", "", "")]
    public async Task RegistrarLlegada(string usuario, string? curp, string cita, string mensajes, string estadoCita)
    {
        var claveCita = await CitaAsync(cita);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.RegistrarLlegadaAsync(curp, claveCita);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(estadoCita, claveCita is { } clave ? await ConsultasPrueba.EstadoCitaAsync(fabrica.CadenaConexion, clave) : string.Empty);
    }

    /// <summary>Registrar llegadas es solo de recepción.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.JefeWebLlegada, RutasWeb.RegistrarLlegada)]
    public async Task RegistrarLlegada_SinRolDeRecepcion_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Recepcion)]
    public async Task RegistrarLlegada_SinTokenAntifalsificacion_Regresa400(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.RegistrarLlegada, new Dictionary<string, string>
        {
            ["Curp"] = ConCitas,
            ["Entrada.ClaveCita"] = Guid.NewGuid().ToString(),
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    /// <summary>La clave de la cita del médico de las llegadas en esa <c>fecha|hora</c>, o nula si no se indica.</summary>
    private async Task<Guid?> CitaAsync(string cita)
    {
        if (cita.Length == 0)
        {
            return null;
        }

        var partes = cita.Split('|');
        var espacio = await ConsultasPrueba.ClaveEspacioAsync(
            fabrica.CadenaConexion,
            UsuariosPrueba.MedicoLlegada,
            DateOnly.Parse(partes[0], CultureInfo.InvariantCulture),
            TimeOnly.Parse(partes[1], CultureInfo.InvariantCulture));
        return await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacio);
    }
}
