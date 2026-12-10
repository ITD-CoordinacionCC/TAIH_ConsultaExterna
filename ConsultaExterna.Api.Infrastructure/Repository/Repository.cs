using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;

namespace ConsultaExterna.Api.Infrastructure.Repository;

/// <summary>Base de los repositorios con Dapper: todo valor viaja como parámetro tipado.</summary>
public abstract class Repository<T> : IRepository<T>
    where T : class
{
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
}
