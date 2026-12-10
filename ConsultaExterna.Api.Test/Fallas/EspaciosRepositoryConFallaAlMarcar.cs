using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Infrastructure.Repository;

namespace ConsultaExterna.Api.Test.Fallas;

/// <summary>
/// Falla al marcar un espacio como ocupado o libre, cuando la cita ya se guardó (CU-04), ya se movió
/// (CU-05) o ya se canceló (CU-06): una falla a mitad del guardado.
/// </summary>
public sealed class EspaciosRepositoryConFallaAlMarcar : IEspaciosRepository
{
    public const string Mensaje = "Falla simulada al marcar el espacio.";

    private readonly EspaciosRepository real = new();

    public Task<List<Espacio>> ListarAsync(DbConnection conexion, CancellationToken cancellationToken) =>
        real.ListarAsync(conexion, cancellationToken);

    public Task<Espacio?> BloquearPorClaveAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken) =>
        real.BloquearPorClaveAsync(transaccion, clave, cancellationToken);

    public Task<Insertado> InsertarAsync(DbTransaction transaccion, Espacio entidad, CancellationToken cancellationToken) =>
        real.InsertarAsync(transaccion, entidad, cancellationToken);

    public Task<List<EspacioDisponible>> ListarLibresAsync(
        DbConnection conexion,
        FiltroDisponibilidad filtro,
        CancellationToken cancellationToken) =>
        real.ListarLibresAsync(conexion, filtro, cancellationToken);

    public Task<EspacioDetalle?> BloquearDetalleAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken) =>
        real.BloquearDetalleAsync(transaccion, clave, cancellationToken);

    public Task<EspacioDetalle> BloquearDetallePorIdAsync(DbTransaction transaccion, long espacioId, CancellationToken cancellationToken) =>
        real.BloquearDetallePorIdAsync(transaccion, espacioId, cancellationToken);

    public Task<List<EspacioDetalle>> BloquearDetallesAsync(
        DbTransaction transaccion,
        long espacioActualId,
        Guid claveNuevo,
        CancellationToken cancellationToken) =>
        real.BloquearDetallesAsync(transaccion, espacioActualId, claveNuevo, cancellationToken);

    public Task MarcarOcupadoAsync(DbTransaction transaccion, long espacioId, bool ocupado, CancellationToken cancellationToken) =>
        throw new InvalidOperationException(Mensaje);
}
