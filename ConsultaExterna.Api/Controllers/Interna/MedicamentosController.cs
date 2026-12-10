using ConsultaExterna.Api.Application.Queries.BuscarMedicamentos;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Medicamentos)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Medico)]
public sealed class MedicamentosController(ISender sender) : ControllerBase
{
    /// <summary>
    /// CU-16: busca en el cuadro básico de Farmacia por nombre genérico, con la existencia de cada
    /// medicamento. Responde 503 si Farmacia no responde la búsqueda.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<MedicamentoResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Buscar([FromQuery] BuscarMedicamentosRequest request, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new BuscarMedicamentosQuery(request.Busqueda!), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Medicamento);
    }
}
