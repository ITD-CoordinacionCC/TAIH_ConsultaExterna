using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>
/// Repositorio genérico. Sus métodos se agregan cuando algún caso de uso los usa; las consultas que
/// no caben aquí van en un repositorio específico que lo extiende.
/// </summary>
public interface IRepository<T>
    where T : class, IEntidad
{
    /// <summary>Todos los registros, en el orden en que se crearon.</summary>
    Task<List<T>> ListarAsync(DbConnection conexion, CancellationToken cancellationToken);

    /// <summary>Lee el registro y lo bloquea hasta que termine la transacción; si no existe, <c>null</c>.</summary>
    Task<T?> BloquearPorClaveAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken);

    /// <summary>Inserta el registro dentro de la transacción y regresa su llave y su clave.</summary>
    Task<Insertado> InsertarAsync(DbTransaction transaccion, T entidad, CancellationToken cancellationToken);
}
