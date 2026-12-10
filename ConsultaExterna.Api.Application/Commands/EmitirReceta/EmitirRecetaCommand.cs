using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.EmitirReceta;

/// <summary>CU-17: el médico (el usuario del token) emite la receta de su consulta abierta y la envía a Farmacia.</summary>
public sealed record EmitirRecetaCommand(Guid ClaveConsulta, Guid ClaveUsuarioMedico, List<NuevaPartida> Partidas)
    : IRequest<Resultado<RecetaResponse>>;
