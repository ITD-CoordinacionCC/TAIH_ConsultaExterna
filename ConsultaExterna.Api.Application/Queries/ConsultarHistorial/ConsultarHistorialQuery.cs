using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarHistorial;

/// <summary>CU-13: una página del historial de consultas del paciente, de la más reciente a la más antigua.</summary>
public sealed record ConsultarHistorialQuery(Guid ClavePaciente, int Pagina) : IRequest<Resultado<List<ConsultaHistorialResponse>>>;
