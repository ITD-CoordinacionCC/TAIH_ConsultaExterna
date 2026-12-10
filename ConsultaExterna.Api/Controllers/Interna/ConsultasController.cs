using System.Security.Claims;
using ConsultaExterna.Api.Application.Commands.IniciarConsulta;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Consultas)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Medico)]
public sealed class ConsultasController(ISender sender) : ControllerBase
{
    /// <summary>
    /// CU-09: el médico abre la consulta de su cita en espera con la valoración inicial; la cita pasa
    /// a <c>EnConsulta</c>.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<Respuesta<ConsultaIniciadaResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Iniciar(IniciarConsultaRequest request, CancellationToken cancellationToken)
    {
        // El médico es el usuario del token: el claim sub lleva la clave del usuario.
        var claveUsuario = Guid.Parse(User.FindFirstValue(ClaimsToken.Sujeto)!);
        var comando = new IniciarConsultaCommand(request.ClaveCita!.Value, claveUsuario, request.AValoracion());
        var resultado = await sender.Send(comando, cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Consulta, StatusCodes.Status201Created);
    }
}
