using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>Módulo que recibe referencias de pacientes (CU-18). Lo implementa el cliente de cada servicio destino.</summary>
public interface IDestinoReferencia
{
    ServicioDestino Servicio { get; }

    /// <summary>
    /// Envía la referencia y regresa el folio que le dio el destino. Falla con <c>Validacion</c> si el
    /// destino la rechaza y con <c>ServicioExterno</c> si no responde o falla.
    /// </summary>
    Task<Resultado<string>> ReferirAsync(ReferenciaEnviada referencia, CancellationToken cancellationToken);
}
