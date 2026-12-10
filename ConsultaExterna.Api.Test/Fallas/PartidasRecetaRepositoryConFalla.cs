using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Infrastructure.Repository;

namespace ConsultaExterna.Api.Test.Fallas;

/// <summary>Guarda la primera partida de la receta y falla en la segunda: simula una falla a mitad del guardado.</summary>
public sealed class PartidasRecetaRepositoryConFalla : IRepository<PartidaReceta>
{
    private readonly Repository<PartidaReceta> real = new();
    private int insertadas;

    public Task<List<PartidaReceta>> ListarAsync(DbConnection conexion, CancellationToken cancellationToken) =>
        real.ListarAsync(conexion, cancellationToken);

    public Task<PartidaReceta?> BloquearPorClaveAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken) =>
        real.BloquearPorClaveAsync(transaccion, clave, cancellationToken);

    public Task<Insertado> InsertarAsync(DbTransaction transaccion, PartidaReceta entidad, CancellationToken cancellationToken)
    {
        insertadas++;
        return insertadas == 1
            ? real.InsertarAsync(transaccion, entidad, cancellationToken)
            : throw new InvalidOperationException(EspaciosRepositoryConFalla.Mensaje);
    }
}
