using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>API de Imagenología (ENV-006 y ENV-007).</summary>
public interface IImagenologiaCliente
{
    /// <summary>
    /// Envía la solicitud de estudio y regresa el folio que le dio Imagenología. Falla con
    /// <c>Validacion</c> y el motivo de Imagenología si la rechaza, o con <c>ServicioExterno</c> si no
    /// responde o falla.
    /// </summary>
    Task<Resultado<string>> SolicitarEstudioAsync(EstudioImagenologia estudio, CancellationToken cancellationToken);

    /// <summary>
    /// El estado, las fechas y el informe del estudio con ese folio (ENV-007). Falla con
    /// <c>ServicioExterno</c> si Imagenología no responde, falla o no encuentra el folio que ella dio.
    /// </summary>
    Task<Resultado<ResultadoImagenologia>> ConsultarEstudioAsync(string folio, CancellationToken cancellationToken);
}
