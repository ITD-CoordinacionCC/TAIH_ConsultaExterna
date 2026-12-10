using ConsultaExterna.Api.Application.Commands.ProgramarHorario;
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
[Route(RutasApi.Horarios)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = nameof(Rol.JefeServicio))]
public sealed class HorariosController(ISender sender) : ControllerBase
{
    /// <summary>CU-01: programa el horario de atención de un médico en un consultorio y genera sus espacios.</summary>
    [HttpPost]
    [ProducesResponseType<Respuesta<HorarioAtencionResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Programar(ProgramarHorarioRequest request, CancellationToken cancellationToken)
    {
        var comando = new ProgramarHorarioCommand
        {
            ClaveMedico = request.ClaveMedico!.Value,
            ClaveConsultorio = request.ClaveConsultorio!.Value,
            Fecha = request.Fecha!.Value,
            HoraInicio = request.HoraInicio!.Value,
            HoraFin = request.HoraFin!.Value,
            DuracionMinutos = request.DuracionMinutos!.Value,
        };
        var resultado = await sender.Send(comando, cancellationToken);
        return resultado.ARespuesta(TiposRecurso.HorarioAtencion, StatusCodes.Status201Created);
    }
}
