using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>API externa de Quirófano (ENV-008): recibe solicitudes de cirugía y publica su catálogo de procedimientos.</summary>
public interface IQuirofanoCliente : IDestinoReferencia
{
    /// <summary>Procedimientos del catálogo de Quirófano; falla con <c>ServicioExterno</c> si Quirófano no responde o falla.</summary>
    Task<Resultado<List<ProcedimientoQuirurgicoResponse>>> ListarProcedimientosAsync(CancellationToken cancellationToken);
}
