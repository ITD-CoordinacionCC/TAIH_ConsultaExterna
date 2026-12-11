using ConsultaExterna.Api.Application.Queries.ListarProcedimientosQuirurgicos;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.ProcedimientosQuirurgicos)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Medico)]
public sealed class ProcedimientosQuirurgicosController(ISender sender) : ControllerBase
{
    /// <summary>CU-18: procedimientos del catálogo de Quirófano, para referir a Quirófano. 503 si Quirófano no responde.</summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<ProcedimientoQuirurgicoResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ListarProcedimientosQuirurgicosQuery(), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.ProcedimientoQuirurgico);
    }
}
