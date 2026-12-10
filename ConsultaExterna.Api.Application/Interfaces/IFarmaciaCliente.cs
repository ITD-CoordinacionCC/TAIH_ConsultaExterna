using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>API de Farmacia (ENV-004: FAR-1 y FAR-2).</summary>
public interface IFarmaciaCliente
{
    /// <summary>Medicamentos cuyo nombre o clave coincide con el texto. Falla con <c>ServicioExterno</c> si Farmacia no responde o falla.</summary>
    Task<Resultado<List<Medicamento>>> BuscarMedicamentosAsync(string busqueda, CancellationToken cancellationToken);

    /// <summary>Si hay existencia del medicamento; nula si Farmacia no responde o falla.</summary>
    Task<bool?> HayExistenciaAsync(string claveMedicamento, CancellationToken cancellationToken);
}
