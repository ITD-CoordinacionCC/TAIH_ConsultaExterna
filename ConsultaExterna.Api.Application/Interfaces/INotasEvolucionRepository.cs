using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface INotasEvolucionRepository : IRepository<NotaEvolucion>
{
    /// <summary>
    /// Si la consulta ya tiene nota de evolución. Se lee después de bloquear la consulta, para ver
    /// lo último que se guardó en ella.
    /// </summary>
    Task<bool> ExisteDeConsultaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken);
}
