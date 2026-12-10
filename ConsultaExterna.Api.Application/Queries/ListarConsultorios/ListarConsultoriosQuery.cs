using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarConsultorios;

/// <summary>Catálogo de consultorios para elegirlos en los formularios.</summary>
public sealed record ListarConsultoriosQuery : IRequest<Resultado<List<ConsultorioResponse>>>;
