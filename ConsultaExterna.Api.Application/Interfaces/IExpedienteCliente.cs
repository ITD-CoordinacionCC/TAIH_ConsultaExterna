using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>API de Expediente Clínico (ENV-003).</summary>
public interface IExpedienteCliente
{
    /// <summary>
    /// Integra la nota de la consulta al expediente del paciente y regresa el folio del documento.
    /// Con el mismo folio de la nota, Expediente regresa el folio que ya había dado. Falla con
    /// <c>Validacion</c> si el paciente no tiene expediente o está registrado como fallecido, y con
    /// <c>ServicioExterno</c> si Expediente no responde o falla.
    /// </summary>
    Task<Resultado<string>> RegistrarNotaAsync(NotaExpediente nota, CancellationToken cancellationToken);
}
