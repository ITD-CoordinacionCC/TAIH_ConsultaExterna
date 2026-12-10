using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;
using M = ConsultaExterna.Api.Domain.Entidades.Medico.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class MedicosRepository : Repository<Medico>, IMedicosRepository
{
    private static readonly string Detalle =
        $"SELECT m.{ColumnasComunes.Id.Nombre}, m.{ColumnasComunes.Clave.Nombre}, " +
        $"u.{Usuario.Columnas.Nombre.Nombre} AS {nameof(MedicoDetalle.Nombre)}, " +
        $"e.{Especialidad.Columnas.Nombre.Nombre} AS {nameof(MedicoDetalle.Especialidad)} " +
        $"FROM {Medico.Tabla} m " +
        $"JOIN {Usuario.Tabla} u ON u.{ColumnasComunes.Id.Nombre} = m.{M.UsuarioId.Nombre} " +
        $"JOIN {Especialidad.Tabla} e ON e.{ColumnasComunes.Id.Nombre} = m.{M.EspecialidadId.Nombre}";

    public async Task<List<MedicoDetalle>> ListarDetalleAsync(DbConnection conexion, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            $"{Detalle} ORDER BY u.{Usuario.Columnas.Nombre.Nombre}", cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<MedicoDetalle>(comando)).AsList();
    }

    public async Task<MedicoDetalle?> BloquearDetalleAsync(
        DbTransaction transaccion,
        Guid clave,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            $"{Detalle} WHERE m.{ColumnasComunes.Clave.Nombre} = @{ColumnasComunes.Clave.Nombre} FOR UPDATE OF m",
            Parametros((ColumnasComunes.Clave, clave)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<MedicoDetalle>(comando);
    }
}
