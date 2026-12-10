using System.Data;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Columna de una tabla con el tipo y el tamaño exactos que usa su parámetro.</summary>
public sealed record Columna(string Nombre, DbType Tipo, int? Tamano = null);
