using ConsultaExterna.Api.Application.Queries.ConsultarIndicadores;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Indicadores)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.JefeServicio)]
public sealed class IndicadoresController(ISender sender) : ControllerBase
{
    /// <summary>
    /// CU-21: por especialidad, la espera promedio de la llegada al inicio de la consulta, los días
    /// promedio entre que se agenda la cita y su fecha, y las citas atendidas y canceladas de un rango
    /// de hasta 31 días, opcionalmente de una especialidad.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<IndicadoresEspecialidadResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarIndicadores([FromQuery] ConsultarIndicadoresRequest request, CancellationToken cancellationToken)
    {
        var query = new ConsultarIndicadoresQuery(request.Desde!.Value, request.Hasta!.Value, request.ClaveEspecialidad);
        var resultado = await sender.Send(query, cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.IndicadoresOportunidad);
    }
}
