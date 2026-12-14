using ConsultaExterna.Api.Application.Commands.RecibirSolicitudCita;
using ConsultaExterna.Api.Application.Queries.ConsultarSolicitudCita;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Externa;

[ApiController]
[Route(RutasApi.SolicitudesCitaExterna)]
[Authorize(Policy = PoliticasAutorizacion.Externa)]
public sealed class SolicitudesCitaController(ISender sender) : ControllerBase
{
    /// <summary>
    /// REC-003: recibe la solicitud de cita de otro módulo y regresa su folio con el estado
    /// <c>SOLICITADA</c>. Recepción la agenda después.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<Respuesta<SolicitudCitaResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Recibir(SolicitudCitaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new RecibirSolicitudCitaCommand(request.ASolicitud()), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.SolicitudCita, StatusCodes.Status201Created);
    }

    /// <summary>
    /// REC-003: el estado de la solicitud y, si ya está <c>PROGRAMADA</c>, la fecha y la hora locales de
    /// su cita. Si la cita se cancela, la solicitud vuelve a <c>SOLICITADA</c>.
    /// </summary>
    [HttpGet("{folio}")]
    [ProducesResponseType<Respuesta<SolicitudCitaResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Consultar(string folio, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ConsultarSolicitudCitaQuery(folio), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.SolicitudCita);
    }
}
