using ConsultaExterna.Api.Application.Queries.ConsultarResultadoEstudio;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Estudios)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Medico)]
public sealed class EstudiosController(ISender sender) : ControllerBase
{
    /// <summary>
    /// CU-15: el estado de un estudio solicitado y, si ya existe, el informe de Imagenología.
    /// Cualquier médico lo puede consultar.
    /// </summary>
    [HttpGet("{clave:guid}")]
    [ProducesResponseType<Respuesta<ResultadoEstudioResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ConsultarResultado(Guid clave, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ConsultarResultadoEstudioQuery(clave), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.ResultadoEstudio);
    }
}
