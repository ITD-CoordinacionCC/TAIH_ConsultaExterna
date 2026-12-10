using System.Data;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Columnas que tienen todas las tablas.</summary>
public static class ColumnasComunes
{
    public static readonly Columna Id = new("id", DbType.Int64);
    public static readonly Columna Clave = new("clave", DbType.Guid);
}
