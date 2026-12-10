using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RegistrarDiagnostico;

/// <summary>CU-10: el médico (el usuario del token) registra un diagnóstico en su consulta abierta.</summary>
public sealed record RegistrarDiagnosticoCommand(Guid ClaveConsulta, Guid ClaveUsuarioMedico, NuevoDiagnostico Diagnostico)
    : IRequest<Resultado<DiagnosticoResponse>>;
