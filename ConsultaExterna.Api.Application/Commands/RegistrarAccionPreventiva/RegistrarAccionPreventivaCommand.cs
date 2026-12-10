using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RegistrarAccionPreventiva;

/// <summary>CU-12: el médico (el usuario del token) registra una acción preventiva en su consulta abierta.</summary>
public sealed record RegistrarAccionPreventivaCommand(Guid ClaveConsulta, Guid ClaveUsuarioMedico, NuevaAccionPreventiva Accion)
    : IRequest<Resultado<AccionPreventivaResponse>>;
