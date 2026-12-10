using ConsultaExterna.Api.Application.Queries.ConsultarDisponibilidad;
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
[Route(RutasApi.Espacios)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = nameof(Rol.Recepcion))]
public sealed class EspaciosController(ISender sender) : ControllerBase
{
    /// <summary>CU-02: espacios libres de una especialidad en una fecha, opcionalmente de un médico.</summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<EspacioDisponibleResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarDisponibilidad(
        [FromQuery] ConsultarDisponibilidadRequest request,
        CancellationToken cancellationToken)
    {
        var query = new ConsultarDisponibilidadQuery(request.ClaveEspecialidad!.Value, request.Fecha!.Value, request.ClaveMedico);
        var resultado = await sender.Send(query, cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Espacio);
    }
}
