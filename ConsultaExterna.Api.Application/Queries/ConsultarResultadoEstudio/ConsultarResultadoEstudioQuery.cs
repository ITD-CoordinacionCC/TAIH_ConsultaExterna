using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarResultadoEstudio;

/// <summary>CU-15: el estado y, si ya existe, el informe del estudio con esa clave.</summary>
public sealed record ConsultarResultadoEstudioQuery(Guid ClaveEstudio) : IRequest<Resultado<ResultadoEstudioResponse>>;
