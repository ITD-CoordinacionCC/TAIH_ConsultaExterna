using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace ConsultaExterna.Api.Infrastructure.Context;

public sealed class ConexionesBaseDatos(
    [FromKeyedServices(NombresConexion.Escritura)] NpgsqlDataSource escritura,
    [FromKeyedServices(NombresConexion.Lectura)] NpgsqlDataSource lectura) : IConexionesBaseDatos
{
    public async Task<DbConnection> AbrirEscrituraAsync(CancellationToken cancellationToken) =>
        await escritura.OpenConnectionAsync(cancellationToken);

    public async Task<DbConnection> AbrirLecturaAsync(CancellationToken cancellationToken) =>
        await lectura.OpenConnectionAsync(cancellationToken);
}
