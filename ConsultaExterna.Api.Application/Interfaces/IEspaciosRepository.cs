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

    /// <summary>
    /// Lee con su detalle y bloquea, en orden de llave, el espacio actual de una cita y el espacio al
    /// que se mueve. Si son el mismo regresa uno solo, y si el nuevo no existe, solo el actual.
    /// Bloquear siempre en el mismo orden evita que dos reprogramaciones cruzadas se esperen entre sí.
    /// </summary>
    Task<List<EspacioDetalle>> BloquearDetallesAsync(
        DbTransaction transaccion,
        long espacioActualId,
        Guid claveNuevo,
        CancellationToken cancellationToken);

    /// <summary>Lee el espacio de una cita con su detalle y lo bloquea hasta que termine la transacción.</summary>
    Task<EspacioDetalle> BloquearDetallePorIdAsync(DbTransaction transaccion, long espacioId, CancellationToken cancellationToken);

    /// <summary>Marca el espacio como ocupado o libre dentro de la transacción.</summary>
    Task MarcarOcupadoAsync(DbTransaction transaccion, long espacioId, bool ocupado, CancellationToken cancellationToken);
}
