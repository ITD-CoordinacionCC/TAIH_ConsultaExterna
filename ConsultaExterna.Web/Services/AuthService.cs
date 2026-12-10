using System.Net.Http.Json;
using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>POST api/auth/token</c>.</summary>
public sealed class AuthService(HttpClient http) : IAuthService
{
    public async Task<ResultadoApi<TokenModel>> IniciarSesionAsync(
        CredencialesModel credenciales,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Token, credenciales, cancellationToken);
        return await LectorRespuestas.LeerAsync<TokenModel>(respuesta, cancellationToken);
    }
}
