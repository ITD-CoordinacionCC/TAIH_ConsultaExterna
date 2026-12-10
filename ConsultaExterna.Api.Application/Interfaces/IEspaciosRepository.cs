using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IEspaciosRepository : IRepository<Espacio>
{
    /// <summary>Espacios no ocupados que empiezan después de <c>Ahora</c>, ordenados por hora y médico.</summary>
    Task<List<EspacioDisponible>> ListarLibresAsync(
        DbConnection conexion,
        FiltroDisponibilidad filtro,
        CancellationToken cancellationToken);

    /// <summary>Lee el espacio con su fecha, médico y consultorio y lo bloquea hasta que termine la transacción.</summary>
    Task<EspacioDetalle?> BloquearDetalleAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken);

    /// <summary>Marca el espacio como ocupado o libre dentro de la transacción.</summary>
    Task MarcarOcupadoAsync(DbTransaction transaccion, long espacioId, bool ocupado, CancellationToken cancellationToken);
}
