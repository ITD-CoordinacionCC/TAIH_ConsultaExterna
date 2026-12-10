using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace ConsultaExterna.Web.Services;

/// <summary>Agrega a cada llamada a la API el JWT que viaja cifrado dentro de la cookie de sesión.</summary>
public sealed class TokenApiHandler(IHttpContextAccessor accesoContexto) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await accesoContexto.HttpContext!.GetTokenAsync(SesionUsuario.NombreToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken);
    }
}
