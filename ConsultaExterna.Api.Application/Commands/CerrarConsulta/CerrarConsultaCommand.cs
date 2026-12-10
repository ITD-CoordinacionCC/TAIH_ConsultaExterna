using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.CerrarConsulta;

/// <summary>CU-19: el médico cierra su consulta con el plan de manejo y la envía a Expediente Clínico.</summary>
public sealed record CerrarConsultaCommand(Guid ClaveConsulta, Guid ClaveUsuarioMedico, NuevoCierre Cierre)
    : IRequest<Resultado<ConsultaCerradaResponse>>;
