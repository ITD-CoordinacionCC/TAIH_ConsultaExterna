using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class BuscarPacienteTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Recepcion = UsuariosPrueba.RecepcionWebPacientes;

    /// <summary>
    /// CU-03 desde la página. La API de pruebas habla con el Trabajo Social falso. La CURP se envía
    /// en mayúsculas aunque se capture en minúsculas, y al abrir la página sin buscar no se muestran errores.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, PacientesPrueba.CurpVigente,
        "Juan Pérez García · " + PacientesPrueba.CurpVigente + " · 01/01/1980 · Hombre · Vigente hasta 30/06/2027", "")]
    [InlineData(Recepcion, " loxa750315mdgpxn04 ",
        "Ana López · " + PacientesPrueba.CurpSinVigencia + " · 15/03/1975 · Mujer · Sin vigencia", "")]
    [InlineData(Recepcion, "", "", "Captura la CURP.")]
    [InlineData(Recepcion, "PEGJ800101HDGRRN0", "", MensajesError.CurpInvalida)]
    [InlineData(Recepcion, PacientesPrueba.CurpDesconocida, "", MensajesError.PacienteNoEncontrado)]
    [InlineData(Recepcion, PacientesPrueba.CurpConError, "", MensajesError.TrabajoSocialNoDisponible)]
    [InlineData(Recepcion, null, "", "")]
    public async Task BuscarPaciente(string usuario, string? curp, string datos, string mensajes)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(
            curp is null ? RutasWeb.BuscarPaciente : $"{RutasWeb.BuscarPaciente}?Curp={Uri.EscapeDataString(curp)}");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(datos, ClienteWeb.Datos(html));
        Assert.Equal(mensajes, ClienteWeb.Mensajes(html));
    }

    /// <summary>La búsqueda de pacientes es solo de recepción.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.JefeWebPacientes, RutasWeb.BuscarPaciente)]
    public async Task BuscarPaciente_SinRolDeRecepcion_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }
}
