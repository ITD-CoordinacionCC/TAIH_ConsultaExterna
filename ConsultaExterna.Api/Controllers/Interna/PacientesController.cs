using ConsultaExterna.Api.Application.Queries.BuscarPaciente;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Pacientes)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = nameof(Rol.Recepcion))]
public sealed class PacientesController(ISender sender) : ControllerBase
{
    /// <summary>CU-03: busca al paciente en Trabajo Social por su CURP y regresa su vigencia de derechos.</summary>
    [HttpGet]
    [ProducesResponseType<Respuesta<PacienteResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> BuscarPorCurp([FromQuery] BuscarPacienteRequest request, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new BuscarPacienteQuery(request.Curp!), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Paciente);
    }
}
