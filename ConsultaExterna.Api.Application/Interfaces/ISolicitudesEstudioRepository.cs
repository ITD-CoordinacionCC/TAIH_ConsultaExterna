using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface ISolicitudesEstudioRepository : IRepository<SolicitudEstudio>
{
    /// <summary>El paciente, el nombre del médico y su cédula, dentro de la transacción (CU-14).</summary>
    Task<ConsultaParaEstudio> LeerConsultaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken);

    /// <summary>El estudio con esa clave, o nulo si no existe (CU-15).</summary>
    Task<EstudioLeido?> LeerAsync(DbConnection conexion, Guid clave, CancellationToken cancellationToken);
}
