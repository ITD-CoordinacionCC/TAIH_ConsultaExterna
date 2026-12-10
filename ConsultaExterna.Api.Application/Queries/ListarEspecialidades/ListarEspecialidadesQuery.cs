using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarEspecialidades;

/// <summary>Catálogo de especialidades para elegirlas en los formularios.</summary>
public sealed record ListarEspecialidadesQuery : IRequest<Resultado<List<EspecialidadResponse>>>;
