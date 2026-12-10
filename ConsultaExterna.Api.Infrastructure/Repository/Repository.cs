using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;

namespace ConsultaExterna.Api.Infrastructure.Repository;

/// <summary>
/// Repositorio genérico con Dapper: arma el SQL con la tabla y las columnas que declara la entidad,
/// y todo valor viaja como parámetro con el <c>DbType</c> y el tamaño de su columna.
/// </summary>
public class Repository<T> : IRepository<T>
    where T : class, IEntidad
{
    private static readonly string Seleccion =
        $"SELECT {ColumnasComunes.Id.Nombre}, {ColumnasComunes.Clave.Nombre}, {Lista(columna => columna.Nombre)} FROM {T.Tabla}";

    private static readonly string Insercion =
        $"INSERT INTO {T.Tabla} ({Lista(columna => columna.Nombre)}) VALUES ({Lista(columna => $"@{columna.Nombre}")}) " +
        $"RETURNING {ColumnasComunes.Id.Nombre}, {ColumnasComunes.Clave.Nombre}";

    public async Task<List<T>> ListarAsync(DbConnection conexion, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            $"{Seleccion} ORDER BY {ColumnasComunes.Id.Nombre}", cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<T>(comando)).AsList();
    }

    public async Task<T?> BloquearPorClaveAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            $"{Seleccion} WHERE {ColumnasComunes.Clave.Nombre} = @{ColumnasComunes.Clave.Nombre} FOR UPDATE",
            Parametros((ColumnasComunes.Clave, clave)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<T>(comando);
    }

    public async Task<Insertado> InsertarAsync(DbTransaction transaccion, T entidad, CancellationToken cancellationToken)
    {
        var valores = T.ColumnasDatos.ConvertAll(columna => (columna, ValorDe(entidad, columna)));
        var comando = new CommandDefinition(Insercion, Parametros(valores), transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleAsync<Insertado>(comando);
    }

    /// <summary>Crea los parámetros con el <c>DbType</c> y el tamaño de cada columna.</summary>
    protected static DynamicParameters Parametros(params List<(Columna Columna, object? Valor)> valores)
    {
        var parametros = new DynamicParameters();
        foreach (var (columna, valor) in valores)
        {
            parametros.Add(columna.Nombre, valor, columna.Tipo, size: columna.Tamano);
        }

        return parametros;
    }

    private static string Lista(Func<Columna, string> formato) => string.Join(", ", T.ColumnasDatos.Select(formato));

    /// <summary>Lee la propiedad que corresponde a la columna: <c>hora_inicio</c> → <c>HoraInicio</c>.</summary>
    private static object? ValorDe(T entidad, Columna columna)
    {
        var propiedad = string.Concat(columna.Nombre.Split('_').Select(parte => char.ToUpperInvariant(parte[0]) + parte[1..]));
        return typeof(T).GetProperty(propiedad)!.GetValue(entidad);
    }
}
