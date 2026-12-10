using ConsultaExterna.Api.Application.Queries.ListarConsultorios;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Consultorios)]
[Authorize(Policy = PoliticasAutorizacion.Interna)]
public sealed class ConsultoriosController(ISender sender) : ControllerBase
{
    /// <summary>Catálogo de consultorios.</summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<ConsultorioResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ListarConsultoriosQuery(), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Consultorio);
    }
}
