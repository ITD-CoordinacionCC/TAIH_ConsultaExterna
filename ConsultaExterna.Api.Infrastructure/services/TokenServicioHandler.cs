using System.Net.Http.Headers;
using ConsultaExterna.Api.Application.Interfaces;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Firma cada llamada a otro módulo con un token de servicio recién generado, así que nunca
/// viaja un token vencido y no hace falta pedirlo de nuevo cuando el otro módulo responde 401.
/// </summary>
public sealed class TokenServicioHandler(IGeneradorToken generador) : DelegatingHandler
{
    private const string Esquema = "Bearer";

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue(Esquema, generador.GenerarServicio());
        return base.SendAsync(request, cancellationToken);
    }
}
