using System.Text.RegularExpressions;

namespace ConsultaExterna.Web.Test.Helpers;

/// <summary>Navega la Web como un navegador: guarda cookies y envía el token antifalsificación.</summary>
public sealed partial class ClienteWeb(HttpClient http)
{
    private const string CampoAntifalsificacion = "__RequestVerificationToken";

    public Task<HttpResponseMessage> GetAsync(string ruta) => http.GetAsync(ruta);

    public async Task<HttpResponseMessage> IniciarSesionAsync(string usuario, string contrasena, string? returnUrl = null)
    {
        var campos = new Dictionary<string, string>
        {
            ["Entrada.Usuario"] = usuario,
            ["Entrada.Contrasena"] = contrasena,
            ["ReturnUrl"] = returnUrl ?? string.Empty,
            [CampoAntifalsificacion] = await ObtenerTokenAntifalsificacionAsync(RutasWeb.IniciarSesion),
        };
        return await PostFormularioAsync(RutasWeb.IniciarSesion, campos);
    }

    /// <summary>Envía el formulario de cierre de sesión con el token de la página indicada.</summary>
    public async Task<HttpResponseMessage> CerrarSesionAsync(string paginaConFormulario)
    {
        var campos = new Dictionary<string, string>
        {
            [CampoAntifalsificacion] = await ObtenerTokenAntifalsificacionAsync(paginaConFormulario),
        };
        return await PostFormularioAsync(RutasWeb.CerrarSesion, campos);
    }

    public Task<HttpResponseMessage> PostFormularioAsync(string ruta, Dictionary<string, string> campos) =>
        http.PostAsync(ruta, new FormUrlEncodedContent(campos));

    private async Task<string> ObtenerTokenAntifalsificacionAsync(string ruta)
    {
        using var respuesta = await http.GetAsync(ruta);
        var html = await respuesta.Content.ReadAsStringAsync();
        return TokenAntifalsificacion().Match(html).Groups[1].Value;
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenAntifalsificacion();
}
