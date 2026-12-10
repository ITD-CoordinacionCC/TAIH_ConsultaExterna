using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Infrastructure.Repository;

namespace ConsultaExterna.Api.Test.Fallas;

/// <summary>Falla al marcar el espacio como ocupado, cuando la cita ya se guardó: una falla a mitad del guardado.</summary>
public sealed class EspaciosRepositoryConFallaAlOcupar : IEspaciosRepository
{
    public const string Mensaje = "Falla simulada al ocupar el espacio.";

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

    public Task MarcarOcupadoAsync(DbTransaction transaccion, long espacioId, bool ocupado, CancellationToken cancellationToken) =>
        throw new InvalidOperationException(Mensaje);
}
