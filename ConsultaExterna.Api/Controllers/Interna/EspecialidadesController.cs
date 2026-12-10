using ConsultaExterna.Api.Application.Queries.ListarEspecialidades;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Especialidades)]
[Authorize(Policy = PoliticasAutorizacion.Interna)]
public sealed class EspecialidadesController(ISender sender) : ControllerBase
{
    /// <summary>Catálogo de especialidades.</summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<EspecialidadResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ListarEspecialidadesQuery(), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Especialidad);
    }
}
