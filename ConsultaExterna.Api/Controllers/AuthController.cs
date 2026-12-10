using ConsultaExterna.Api.Application.Queries.GenerarToken;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ConsultaExterna.Api.Controllers;

[ApiController]
[Route(RutasApi.Auth)]
[AllowAnonymous]
public sealed class AuthController(ISender sender) : ControllerBase
{
    /// <summary>Emite el token de un usuario del módulo o de una cuenta de servicio de otro módulo.</summary>
    [HttpPost("token")]
    [EnableRateLimiting(PoliticasLimite.Token)]
    [ProducesResponseType<Respuesta<TokenResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GenerarToken(TokenRequest request, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new GenerarTokenQuery(request.Usuario, request.Contrasena), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Token);
    }
}
