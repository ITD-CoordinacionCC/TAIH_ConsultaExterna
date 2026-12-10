using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.BuscarMedicamentos;

public sealed class BuscarMedicamentosHandler(IFarmaciaCliente farmacia)
    : IRequestHandler<BuscarMedicamentosQuery, Resultado<List<MedicamentoResponse>>>
{
    /// <summary>Tope de resultados: por cada uno se consulta su existencia a Farmacia.</summary>
    public const int MaximoResultados = 20;

    public async Task<Resultado<List<MedicamentoResponse>>> Handle(BuscarMedicamentosQuery query, CancellationToken cancellationToken)
    {
        var busqueda = await farmacia.BuscarMedicamentosAsync(query.Busqueda, cancellationToken);
        if (!busqueda.EsExito)
        {
            return Resultado<List<MedicamentoResponse>>.Fallo(busqueda.Falla!.Value, busqueda.Errores);
        }

        // La existencia de cada medicamento se consulta en paralelo; si falla, queda como no disponible.
        var medicamentos = busqueda.Valor!.Take(MaximoResultados).ToList();
        var existencias = await Task.WhenAll(medicamentos.ConvertAll(medicamento =>
            farmacia.HayExistenciaAsync(medicamento.ClaveMedicamento, cancellationToken)));
        return Resultado<List<MedicamentoResponse>>.Exito(medicamentos.Select((medicamento, indice) => new MedicamentoResponse(
            medicamento.ClaveMedicamento,
            medicamento.NombreGenerico,
            medicamento.Presentacion,
            medicamento.ViaAdministracion,
            existencias[indice])).ToList());
    }
}
