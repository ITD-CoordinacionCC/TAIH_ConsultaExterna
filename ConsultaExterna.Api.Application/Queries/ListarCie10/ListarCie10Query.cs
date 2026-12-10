using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarCie10;

/// <summary>Catálogo CIE-10 reducido, en orden de código, para elegir el diagnóstico (CU-10).</summary>
public sealed record ListarCie10Query : IRequest<Resultado<List<Cie10Response>>>;
