using ConsultaExterna.Api.Application.Queries.ConsultarCitasPaciente;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Externa;

[ApiController]
[Route(RutasApi.CitasPacienteExterna)]
[Authorize(Policy = PoliticasAutorizacion.Externa)]
public sealed class CitasPacienteController(ISender sender) : ControllerBase
{
    /// <summary>
    /// REC-001: todas las citas del paciente, en orden de fecha y hora, con su especialidad, su estado y
    /// si el paciente asistió (se registró su llegada). Un paciente sin citas regresa una lista vacía.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<RespuestaLista<CitaPacienteResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Listar(Guid clavePaciente, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ConsultarCitasPacienteQuery(clavePaciente), cancellationToken);
        return resultado.ARespuestaLista(TiposRecurso.Cita);
    }
}
