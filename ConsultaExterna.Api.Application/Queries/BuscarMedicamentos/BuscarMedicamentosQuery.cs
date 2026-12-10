using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.BuscarMedicamentos;

/// <summary>CU-16: medicamentos del cuadro básico de Farmacia que coinciden con el texto, con su existencia.</summary>
public sealed record BuscarMedicamentosQuery(string Busqueda) : IRequest<Resultado<List<MedicamentoResponse>>>;
