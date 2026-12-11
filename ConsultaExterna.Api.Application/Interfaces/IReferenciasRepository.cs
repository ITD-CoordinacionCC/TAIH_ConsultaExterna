using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IReferenciasRepository : IRepository<Referencia>
{
    /// <summary>El paciente y el médico de la consulta, dentro de la transacción (CU-18).</summary>
    Task<ConsultaParaReferencia> LeerConsultaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken);

    /// <summary>El diagnóstico de la consulta con ese código CIE-10, o nulo si la consulta no lo tiene.</summary>
    Task<DiagnosticoReferencia?> LeerDiagnosticoAsync(
        DbTransaction transaccion,
        long consultaId,
        string codigoCie10,
        CancellationToken cancellationToken);

    /// <summary>El siguiente número del folio de las referencias.</summary>
    Task<long> SiguienteNumeroAsync(DbTransaction transaccion, CancellationToken cancellationToken);
}
