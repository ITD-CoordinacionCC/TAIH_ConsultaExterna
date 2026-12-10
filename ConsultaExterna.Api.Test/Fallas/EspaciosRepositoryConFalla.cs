using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Infrastructure.Repository;

namespace ConsultaExterna.Api.Test.Fallas;

/// <summary>Guarda el primer espacio y falla en el segundo: simula una falla a mitad del guardado.</summary>
public sealed class EspaciosRepositoryConFalla : IRepository<Espacio>
{
    public const string Mensaje = "Falla simulada a mitad del guardado.";

    private readonly Repository<Espacio> real = new();
    private int insertados;

    public Task<List<Espacio>> ListarAsync(DbConnection conexion, CancellationToken cancellationToken) =>
        real.ListarAsync(conexion, cancellationToken);

    public Task<Espacio?> BloquearPorClaveAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken) =>
        real.BloquearPorClaveAsync(transaccion, clave, cancellationToken);

    public Task<Insertado> InsertarAsync(DbTransaction transaccion, Espacio entidad, CancellationToken cancellationToken)
    {
        insertados++;
        return insertados == 1
            ? real.InsertarAsync(transaccion, entidad, cancellationToken)
            : throw new InvalidOperationException(Mensaje);
    }
}
