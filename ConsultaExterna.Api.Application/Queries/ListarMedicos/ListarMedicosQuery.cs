using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarMedicos;

/// <summary>Catálogo de médicos para elegirlos en los formularios.</summary>
public sealed record ListarMedicosQuery : IRequest<Resultado<List<MedicoResponse>>>;
