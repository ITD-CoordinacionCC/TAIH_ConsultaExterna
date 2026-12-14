using ConsultaExterna.Api.Application.Queries.ListarSolicitudesPendientes;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.SolicitudesCita)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Recepcion)]
public sealed class SolicitudesPendientesController(ISender sender) : ControllerBase
{
    /// <summary>
    /// REC-003: las solicitudes de cita de otros módulos que recepción tiene por agendar, por fecha
    /// sugerida. Cada una se agenda con el CU-04 indicando su clave.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<SolicitudPendienteResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ListarSolicitudesPendientesQuery(), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.SolicitudCita);
    }
}
