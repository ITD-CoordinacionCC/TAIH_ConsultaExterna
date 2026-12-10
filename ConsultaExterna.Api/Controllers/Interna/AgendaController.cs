using System.Security.Claims;
using ConsultaExterna.Api.Application.Queries.ConsultarAgenda;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Agenda)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Medico)]
public sealed class AgendaController(ISender sender) : ControllerBase
{
    /// <summary>
    /// CU-08: citas del médico autenticado en la fecha, sin las canceladas, en orden de hora y con la
    /// hora de llegada de los pacientes que ya llegaron.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<CitaAgendaResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Consultar([FromQuery] ConsultarAgendaRequest request, CancellationToken cancellationToken)
    {
        // El médico es el usuario del token: el claim sub lleva la clave del usuario.
        var claveUsuario = Guid.Parse(User.FindFirstValue(ClaimsToken.Sujeto)!);
        var resultado = await sender.Send(new ConsultarAgendaQuery(claveUsuario, request.Fecha!.Value), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Cita);
    }
}
