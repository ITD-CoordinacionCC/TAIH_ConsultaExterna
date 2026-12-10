using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using Dapper;
using N = ConsultaExterna.Api.Domain.Entidades.NotaEvolucion.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class NotasEvolucionRepository : Repository<NotaEvolucion>, INotasEvolucionRepository
{
    private static readonly string ConsultaExiste =
        $"SELECT EXISTS (SELECT 1 FROM {NotaEvolucion.Tabla} WHERE {N.ConsultaId.Nombre} = @{N.ConsultaId.Nombre})";

    public async Task<bool> ExisteDeConsultaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaExiste,
            Parametros((N.ConsultaId, consultaId)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.ExecuteScalarAsync<bool>(comando);
    }
}
