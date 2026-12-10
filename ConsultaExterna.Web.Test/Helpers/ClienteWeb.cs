using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using ConsultaExterna.Api.Test.Helpers;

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

    /// <summary>
    /// Llena el formulario del CU-01 eligiendo médico y consultorio por su nombre en las listas de la
    /// página. Un nombre que no aparece se envía con una clave que no existe.
    /// </summary>
    public async Task<HttpResponseMessage> ProgramarHorarioAsync(SolicitudHorario solicitud)
    {
        using var pagina = await http.GetAsync(RutasWeb.ProgramarHorario);
        var html = await pagina.Content.ReadAsStringAsync();
        var vacia = Guid.Empty.ToString();
        var campos = new Dictionary<string, string>
        {
            ["Entrada.ClaveMedico"] = Opciones(html, "Entrada_ClaveMedico").GetValueOrDefault(solicitud.Medico, vacia),
            ["Entrada.ClaveConsultorio"] = Opciones(html, "Entrada_ClaveConsultorio").GetValueOrDefault(solicitud.Consultorio, vacia),
            ["Entrada.Fecha"] = solicitud.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["Entrada.HoraInicio"] = solicitud.HoraInicio,
            ["Entrada.HoraFin"] = solicitud.HoraFin,
            ["Entrada.DuracionMinutos"] = solicitud.DuracionMinutos.ToString(CultureInfo.InvariantCulture),
            [CampoAntifalsificacion] = TokenAntifalsificacion().Match(html).Groups[1].Value,
        };
        return await PostFormularioAsync(RutasWeb.ProgramarHorario, campos);
    }

    public Task<HttpResponseMessage> PostFormularioAsync(string ruta, Dictionary<string, string> campos) =>
        http.PostAsync(ruta, new FormUrlEncodedContent(campos));

    private async Task<string> ObtenerTokenAntifalsificacionAsync(string ruta)
    {
        using var respuesta = await http.GetAsync(ruta);
        var html = await respuesta.Content.ReadAsStringAsync();
        return TokenAntifalsificacion().Match(html).Groups[1].Value;
    }

    /// <summary>Opciones de una lista: el nombre visible, sin la especialidad, y su valor.</summary>
    private static Dictionary<string, string> Opciones(string html, string id) =>
        Opcion().Matches(Lista(id).Match(html).Groups[1].Value)
            .Where(opcion => opcion.Groups[1].Value.Length > 0)
            .ToDictionary(
                opcion => WebUtility.HtmlDecode(opcion.Groups[2].Value).Split(" · ")[0],
                opcion => opcion.Groups[1].Value);

    private static Regex Lista(string id) => new($"<select[^>]*id=\"{id}\"[^>]*>(.*?)</select>", RegexOptions.Singleline);

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenAntifalsificacion();

    [GeneratedRegex("<option value=\"([^\"]*)\">([^<]*)</option>")]
    private static partial Regex Opcion();
}
