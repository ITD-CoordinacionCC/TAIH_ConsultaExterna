using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.IniciarConsulta;

/// <summary>CU-09: el médico (el usuario del token) abre la consulta de su cita en espera con la valoración inicial.</summary>
public sealed record IniciarConsultaCommand(Guid ClaveCita, Guid ClaveUsuarioMedico, Valoracion Valoracion)
    : IRequest<Resultado<ConsultaIniciadaResponse>>;
