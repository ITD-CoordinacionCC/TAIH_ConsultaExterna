using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ConsultaExterna.Api.Test.BaseDatos;

namespace ConsultaExterna.Api.Test.Helpers;

public sealed class ApiCliente(HttpClient http)
{
    public Task<HttpResponseMessage> PostJsonAsync(string ruta, object cuerpo) => http.PostAsJsonAsync(ruta, cuerpo);

    public Task<HttpResponseMessage> GetAsync(string ruta) => http.GetAsync(ruta);

    /// <summary>Pide un token y regresa su valor para enviarlo como <c>Bearer</c>.</summary>
    public async Task<string> GetToken(string usuario, string contrasena)
    {
        using var respuesta = await PostJsonAsync(Rutas.Token, new { usuario, contrasena });
        respuesta.EnsureSuccessStatusCode();
        using var json = await LeerJsonAsync(respuesta);
        return Atributos(json).GetProperty("token").GetString()!;
    }

    /// <summary>Envía en adelante el token del usuario de prueba en cada solicitud.</summary>
    public async Task AutenticarAsync(string usuario) => UsarToken(await GetToken(usuario, UsuariosPrueba.Contrasena));

    /// <summary>Envía en adelante el token dado, por ejemplo uno generado por otro módulo.</summary>
    public void UsarToken(string token) => http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    /// <summary>Lee un catálogo de la API como un diccionario de nombre a clave.</summary>
    public async Task<Dictionary<string, Guid>> CatalogoAsync(string ruta)
    {
        using var respuesta = await GetAsync(ruta);
        respuesta.EnsureSuccessStatusCode();
        using var json = await LeerJsonAsync(respuesta);
        return json.RootElement.GetProperty("data").EnumerateArray()
            .Select(recurso => recurso.GetProperty("attributes"))
            .ToDictionary(atributos => atributos.GetProperty("nombre").GetString()!, atributos => atributos.GetProperty("clave").GetGuid());
    }

    public static async Task<JsonDocument> LeerJsonAsync(HttpResponseMessage respuesta) =>
        JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());

    public static JsonElement Atributos(JsonDocument json) =>
        json.RootElement.GetProperty("data").GetProperty("attributes");

    public static async Task<List<string>> LeerErroresAsync(HttpResponseMessage respuesta)
    {
        using var json = await LeerJsonAsync(respuesta);
        return json.RootElement.GetProperty("errors").EnumerateArray().Select(error => error.GetString()!).ToList();
    }
}
