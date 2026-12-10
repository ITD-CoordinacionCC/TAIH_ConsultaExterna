using ConsultaExterna.Api.Application.Commands.AgendarCita;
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
[Route(RutasApi.Citas)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = nameof(Rol.Recepcion))]
public sealed class CitasController(ISender sender) : ControllerBase
{
    /// <summary>CU-04: agenda una cita en un espacio libre para un paciente con vigencia de derechos.</summary>
    [HttpPost]
    [ProducesResponseType<Respuesta<CitaResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Agendar(AgendarCitaRequest request, CancellationToken cancellationToken)
    {
        var comando = new AgendarCitaCommand(request.ClavePaciente!.Value, request.ClaveEspacio!.Value, request.Motivo!);
        var resultado = await sender.Send(comando, cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Cita, StatusCodes.Status201Created);
    }
}
