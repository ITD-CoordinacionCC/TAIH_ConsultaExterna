using System.Net;
using System.Text.Encodings.Web;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Services;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class IniciarSesionTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWeb, null, RutasWeb.Inicio)]
    [InlineData(UsuariosPrueba.RecepcionWeb, RutasWeb.Inicio, RutasWeb.Inicio)]
    [InlineData(UsuariosPrueba.RecepcionWeb, "https://sitio-externo.example/", RutasWeb.Inicio)]
    public async Task IniciarSesion_ConCredencialesValidas_GuardaElTokenEnUnaCookieSegura(
        string usuario, string? returnUrl, string destino)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());

        using var respuesta = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena, returnUrl);

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.Equal(destino, respuesta.Headers.Location!.OriginalString);
        var cookie = respuesta.Headers.GetValues("Set-Cookie").Single(valor => valor.StartsWith(SesionUsuario.NombreCookie));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);

        using var inicio = await cliente.GetAsync(RutasWeb.Inicio);
        Assert.Equal(HttpStatusCode.OK, inicio.StatusCode);
        Assert.Contains(UsuariosPrueba.NombreRecepcionWeb, await inicio.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData(UsuariosPrueba.MedicoWebIncorrecta, UsuariosPrueba.ContrasenaIncorrecta, "Usuario o contraseña incorrectos.")]
    [InlineData("", UsuariosPrueba.Contrasena, "Escribe tu usuario.")]
    public async Task IniciarSesion_ConDatosInvalidos_MuestraElErrorSinCrearSesion(
        string usuario, string contrasena, string error)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());

        using var respuesta = await cliente.IniciarSesionAsync(usuario, contrasena);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Contains(HtmlEncoder.Default.Encode(error), await respuesta.Content.ReadAsStringAsync());
        Assert.False(respuesta.Headers.TryGetValues("Set-Cookie", out var cookies)
            && cookies.Any(valor => valor.StartsWith(SesionUsuario.NombreCookie)));
    }

    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWeb)]
    public async Task IniciarSesion_SinTokenAntifalsificacion_Regresa400(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        var campos = new Dictionary<string, string>
        {
            ["Entrada.Usuario"] = usuario,
            ["Entrada.Contrasena"] = UsuariosPrueba.Contrasena,
        };

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.IniciarSesion, campos);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(UsuariosPrueba.JefeWebCerrarSesion)]
    public async Task CerrarSesion_ConSesionIniciada_TerminaLaSesion(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var inicioSesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.CerrarSesionAsync(RutasWeb.Inicio);

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.Equal(RutasWeb.IniciarSesion, respuesta.Headers.Location!.OriginalString);
        using var inicio = await cliente.GetAsync(RutasWeb.Inicio);
        Assert.Equal(HttpStatusCode.Redirect, inicio.StatusCode);
    }

    [Theory]
    [InlineData(RutasWeb.Inicio, "/Acceso/IniciarSesion?ReturnUrl=%2F")]
    [InlineData(RutasWeb.ProgramarHorario, "/Acceso/IniciarSesion?ReturnUrl=%2FHorarios%2FProgramar")]
    [InlineData(RutasWeb.ConsultarDisponibilidad, "/Acceso/IniciarSesion?ReturnUrl=%2FCitas%2FDisponibilidad")]
    [InlineData(RutasWeb.BuscarPaciente, "/Acceso/IniciarSesion?ReturnUrl=%2FCitas%2FBuscarPaciente")]
    [InlineData(RutasWeb.AgendarCita, "/Acceso/IniciarSesion?ReturnUrl=%2FCitas%2FAgendar")]
    [InlineData(RutasWeb.ReprogramarCita, "/Acceso/IniciarSesion?ReturnUrl=%2FCitas%2FReprogramar")]
    [InlineData(RutasWeb.NegociarHub,
        "/Acceso/IniciarSesion?ReturnUrl=%2Fhubs%2Fdisponibilidad%2Fnegotiate%3FnegotiateVersion%3D1")]
    public async Task PaginaProtegida_SinSesion_RedirigeAlInicioDeSesion(string ruta, string destino)
    {
        using var respuesta = await new ClienteWeb(fabrica.CrearCliente()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.EndsWith(destino, respuesta.Headers.Location!.OriginalString);
    }
}
