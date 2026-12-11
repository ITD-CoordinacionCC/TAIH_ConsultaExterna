using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.ReferirPaciente;

/// <summary>CU-18: el médico (el usuario del token) refiere al paciente de su consulta abierta a otro servicio.</summary>
public sealed record ReferirPacienteCommand(Guid ClaveConsulta, Guid ClaveUsuarioMedico, NuevaReferencia Referencia)
    : IRequest<Resultado<ReferenciaResponse>>;
