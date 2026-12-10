using ConsultaExterna.Api.Application.Queries.ListarMedicos;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Medicos)]
[Authorize(Policy = PoliticasAutorizacion.Interna)]
public sealed class MedicosController(ISender sender) : ControllerBase
{
    /// <summary>Catálogo de médicos con su especialidad, ordenado por nombre.</summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<MedicoResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ListarMedicosQuery(), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Medico);
    }
}
