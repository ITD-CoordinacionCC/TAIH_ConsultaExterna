using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarHojaIndicaciones;

/// <summary>CU-20: la hoja de indicaciones de una consulta cerrada.</summary>
public sealed record ConsultarHojaIndicacionesQuery(Guid ClaveConsulta) : IRequest<Resultado<HojaIndicacionesResponse>>;
