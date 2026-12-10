using ConsultaExterna.Api.Application.Queries.ConsultarHistorial;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.HistorialPaciente)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Medico)]
public sealed class HistorialController(ISender sender) : ControllerBase
{
    /// <summary>
    /// CU-13: una página de las consultas del paciente en este módulo, de la más reciente a la más
    /// antigua, con su médico, sus diagnósticos y su estado. Cualquier médico la puede ver.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<ConsultaHistorialResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Consultar(
        Guid clavePaciente,
        [FromQuery] ConsultarHistorialRequest request,
        CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ConsultarHistorialQuery(clavePaciente, request.Pagina!.Value), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Consulta);
    }
}
