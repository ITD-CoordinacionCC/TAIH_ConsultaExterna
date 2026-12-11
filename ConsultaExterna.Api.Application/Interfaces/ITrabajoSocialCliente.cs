using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>API externa de Trabajo Social: pacientes (ENV-001) y canalizaciones (ENV-002).</summary>
public interface ITrabajoSocialCliente : IDestinoReferencia
{
    /// <summary>
    /// El paciente con esa CURP y su vigencia de derechos. Falla con <c>NoEncontrado</c> si Trabajo
    /// Social no lo conoce y con <c>ServicioExterno</c> si no responde o falla.
    /// </summary>
    Task<Resultado<Paciente>> BuscarPorCurpAsync(string curp, CancellationToken cancellationToken);

    /// <summary>
    /// El paciente con esa clave y su vigencia de derechos. Falla con <c>NoEncontrado</c> si Trabajo
    /// Social no lo conoce y con <c>ServicioExterno</c> si no responde o falla.
    /// </summary>
    Task<Resultado<Paciente>> ObtenerPorClaveAsync(Guid clave, CancellationToken cancellationToken);
}
