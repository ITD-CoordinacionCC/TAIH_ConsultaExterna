using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarProcedimientosQuirurgicos;

/// <summary>El catálogo es de Quirófano: se le pregunta cada vez y no se guarda.</summary>
public sealed class ListarProcedimientosQuirurgicosHandler(IQuirofanoCliente quirofano)
    : IRequestHandler<ListarProcedimientosQuirurgicosQuery, Resultado<List<ProcedimientoQuirurgicoResponse>>>
{
    public Task<Resultado<List<ProcedimientoQuirurgicoResponse>>> Handle(
        ListarProcedimientosQuirurgicosQuery query,
        CancellationToken cancellationToken) =>
        quirofano.ListarProcedimientosAsync(cancellationToken);
}
