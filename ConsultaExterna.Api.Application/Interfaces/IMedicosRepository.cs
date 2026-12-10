using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IMedicosRepository : IRepository<Medico>
{
    /// <summary>Médicos con su nombre y especialidad, ordenados por nombre.</summary>
    Task<List<MedicoDetalle>> ListarDetalleAsync(DbConnection conexion, CancellationToken cancellationToken);

    /// <summary>Lee al médico con su nombre y especialidad y lo bloquea hasta que termine la transacción.</summary>
    Task<MedicoDetalle?> BloquearDetalleAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken);
}
