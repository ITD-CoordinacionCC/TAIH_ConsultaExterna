using System.Security.Claims;
using ConsultaExterna.Api.Application.Commands.CerrarConsulta;
using ConsultaExterna.Api.Application.Commands.EmitirReceta;
using ConsultaExterna.Api.Application.Commands.IniciarConsulta;
using ConsultaExterna.Api.Application.Commands.ReferirPaciente;
using ConsultaExterna.Api.Application.Commands.RegistrarAccionPreventiva;
using ConsultaExterna.Api.Application.Commands.RegistrarDiagnostico;
using ConsultaExterna.Api.Application.Commands.RegistrarNotaEvolucion;
using ConsultaExterna.Api.Application.Commands.SolicitarEstudio;
using ConsultaExterna.Api.Application.Queries.ConsultarHojaIndicaciones;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.requests;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Controllers.Interna;

[ApiController]
[Route(RutasApi.Consultas)]
[Authorize(Policy = PoliticasAutorizacion.Interna, Roles = Roles.Medico)]
public sealed class ConsultasController(ISender sender) : ControllerBase
{
    /// <summary>
    /// CU-09: el médico abre la consulta de su cita en espera con la valoración inicial; la cita pasa
    /// a <c>EnConsulta</c>.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<Respuesta<ConsultaIniciadaResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Iniciar(IniciarConsultaRequest request, CancellationToken cancellationToken)
    {
        var comando = new IniciarConsultaCommand(request.ClaveCita!.Value, ClaveUsuario(), request.AValoracion());
        var resultado = await sender.Send(comando, cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Consulta, StatusCodes.Status201Created);
    }

    /// <summary>
    /// CU-10: el médico registra un diagnóstico CIE-10 en su consulta abierta. Solo un diagnóstico
    /// principal por consulta y cada código una sola vez.
    /// </summary>
    [HttpPost("{clave:guid}/diagnosticos")]
    [ProducesResponseType<Respuesta<DiagnosticoResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegistrarDiagnostico(
        Guid clave,
        RegistrarDiagnosticoRequest request,
        CancellationToken cancellationToken)
    {
        var comando = new RegistrarDiagnosticoCommand(clave, ClaveUsuario(), request.ADiagnostico());
        var resultado = await sender.Send(comando, cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Diagnostico, StatusCodes.Status201Created);
    }

    /// <summary>CU-11: el médico registra la nota de evolución de su consulta subsecuente abierta; una por consulta.</summary>
    [HttpPost("{clave:guid}/nota-evolucion")]
    [ProducesResponseType<Respuesta<NotaEvolucionResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegistrarNotaEvolucion(
        Guid clave,
        RegistrarNotaEvolucionRequest request,
        CancellationToken cancellationToken)
    {
        var comando = new RegistrarNotaEvolucionCommand(clave, ClaveUsuario(), request.ANota());
        var resultado = await sender.Send(comando, cancellationToken);
        return resultado.ARespuesta(TiposRecurso.NotaEvolucion, StatusCodes.Status201Created);
    }

    /// <summary>CU-12: el médico registra una orientación, vacunación o detección en su consulta abierta.</summary>
    [HttpPost("{clave:guid}/acciones-preventivas")]
    [ProducesResponseType<Respuesta<AccionPreventivaResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RegistrarAccionPreventiva(
        Guid clave,
        RegistrarAccionPreventivaRequest request,
        CancellationToken cancellationToken)
    {
        var comando = new RegistrarAccionPreventivaCommand(clave, ClaveUsuario(), request.AAccion());
        var resultado = await sender.Send(comando, cancellationToken);
        return resultado.ARespuesta(TiposRecurso.AccionPreventiva, StatusCodes.Status201Created);
    }

    /// <summary>
    /// CU-19: el médico cierra su consulta abierta con el plan de manejo; la nota se integra al
    /// expediente del paciente, la consulta pasa a <c>Cerrada</c> y la cita a <c>Atendida</c>.
    /// </summary>
    [HttpPost("{clave:guid}/cierre")]
    [ProducesResponseType<Respuesta<ConsultaCerradaResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Cerrar(Guid clave, CerrarConsultaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new CerrarConsultaCommand(clave, ClaveUsuario(), request.ACierre()), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Consulta);
    }

    /// <summary>
    /// CU-17: el médico emite la receta de su consulta abierta, con una a cinco partidas, y la envía a
    /// Farmacia. Una consulta tiene a lo más una receta.
    /// </summary>
    [HttpPost("{clave:guid}/receta")]
    [ProducesResponseType<Respuesta<RecetaResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> EmitirReceta(Guid clave, EmitirRecetaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new EmitirRecetaCommand(clave, ClaveUsuario(), request.APartidas()), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Receta, StatusCodes.Status201Created);
    }

    /// <summary>
    /// CU-14: el médico solicita un estudio de imagen en su consulta abierta y lo envía a
    /// Imagenología. Una consulta puede tener varios estudios.
    /// </summary>
    [HttpPost("{clave:guid}/estudios")]
    [ProducesResponseType<Respuesta<SolicitudEstudioResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> SolicitarEstudio(Guid clave, SolicitarEstudioRequest request, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new SolicitarEstudioCommand(clave, ClaveUsuario(), request.AEstudio()), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.SolicitudEstudio, StatusCodes.Status201Created);
    }

    /// <summary>
    /// CU-18: el médico refiere al paciente de su consulta abierta a Quirófano, Piso Hospitalario,
    /// Urgencias o Trabajo Social, con un diagnóstico de la consulta que la justifica. Una consulta
    /// puede tener varias referencias.
    /// </summary>
    [HttpPost("{clave:guid}/referencias")]
    [ProducesResponseType<Respuesta<ReferenciaResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ReferirPaciente(Guid clave, ReferirPacienteRequest request, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ReferirPacienteCommand(clave, ClaveUsuario(), request.AReferencia()), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.Referencia, StatusCodes.Status201Created);
    }

    /// <summary>
    /// CU-20: la hoja de indicaciones de una consulta cerrada, para entregarla al paciente y su
    /// familia. Cualquier médico la puede consultar.
    /// </summary>
    [HttpGet("{clave:guid}/hoja-indicaciones")]
    [ProducesResponseType<Respuesta<HojaIndicacionesResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaErrores>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarHojaIndicaciones(Guid clave, CancellationToken cancellationToken)
    {
        var resultado = await sender.Send(new ConsultarHojaIndicacionesQuery(clave), cancellationToken);
        return resultado.ARespuesta(TiposRecurso.HojaIndicaciones);
    }

    /// <summary>El médico es el usuario del token: el claim sub lleva la clave del usuario.</summary>
    private Guid ClaveUsuario() => Guid.Parse(User.FindFirstValue(ClaimsToken.Sujeto)!);
}
