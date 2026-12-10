using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Código del catálogo CIE-10 reducido.</summary>
public sealed class Cie10 : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna Codigo = new("codigo", DbType.String, Longitudes.CodigoCie10);
        public static readonly Columna Descripcion = new("descripcion", DbType.String, Longitudes.DescripcionCie10);
    }

    public static string Tabla => "cie10";

    public static List<Columna> ColumnasDatos => [Columnas.Codigo, Columnas.Descripcion];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public string Codigo { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;
}
