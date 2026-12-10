using System.Net.Http.Json;
using System.Text.Json;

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
