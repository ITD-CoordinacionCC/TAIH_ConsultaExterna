using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarIndicadores;

/// <summary>CU-21: indicadores de oportunidad por especialidad de las citas de un rango de fechas; la especialidad es opcional.</summary>
public sealed record ConsultarIndicadoresQuery(DateOnly Desde, DateOnly Hasta, Guid? ClaveEspecialidad)
    : IRequest<Resultado<List<IndicadoresEspecialidadResponse>>>;
