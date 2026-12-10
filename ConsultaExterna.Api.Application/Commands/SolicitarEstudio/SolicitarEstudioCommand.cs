using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.SolicitarEstudio;

/// <summary>CU-14: el médico (el usuario del token) solicita un estudio de imagen en su consulta abierta y lo envía a Imagenología.</summary>
public sealed record SolicitarEstudioCommand(Guid ClaveConsulta, Guid ClaveUsuarioMedico, NuevoEstudio Estudio)
    : IRequest<Resultado<SolicitudEstudioResponse>>;
