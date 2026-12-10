using ConsultaExterna.Api.Application.Queries.ListarCie10;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Cie10)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Medico)]
public sealed class Cie10Controller(ISender sender) : ControllerBase
{
    /// <summary>Catálogo CIE-10 reducido, en orden de código, para elegir el diagnóstico (CU-10).</summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<Cie10Response>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ListarCie10Query(), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Cie10);
    }
}
