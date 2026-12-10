using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>API de Farmacia (ENV-004: FAR-1 y FAR-2; ENV-005: FAR-3).</summary>
public interface IFarmaciaCliente
{
    /// <summary>Medicamentos cuyo nombre o clave coincide con el texto. Falla con <c>ServicioExterno</c> si Farmacia no responde o falla.</summary>
    Task<Resultado<List<Medicamento>>> BuscarMedicamentosAsync(string busqueda, CancellationToken cancellationToken);

    /// <summary>Si hay existencia del medicamento; nula si Farmacia no responde o falla.</summary>
    Task<bool?> HayExistenciaAsync(string claveMedicamento, CancellationToken cancellationToken);

    /// <summary>
    /// Envía la receta (FAR-3) y regresa su folio y su estado en Farmacia. Falla con <c>Validacion</c>
    /// y el motivo de Farmacia si la rechaza, o con <c>ServicioExterno</c> si no responde o falla.
    /// </summary>
    Task<Resultado<RecetaRegistrada>> RegistrarRecetaAsync(RecetaFarmacia receta, CancellationToken cancellationToken);
}
