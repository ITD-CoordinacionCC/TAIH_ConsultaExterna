using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarProcedimientosQuirurgicos;

/// <summary>CU-18: procedimientos del catálogo de Quirófano, para elegir uno al referir a Quirófano.</summary>
public sealed record ListarProcedimientosQuirurgicosQuery : IRequest<Resultado<List<ProcedimientoQuirurgicoResponse>>>;
