using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Consultorio del catálogo propio.</summary>
public sealed class Consultorio : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna Nombre = new("nombre", DbType.String, Longitudes.NombreConsultorio);
    }

    public static string Tabla => "consultorios";

    public static List<Columna> ColumnasDatos => [Columnas.Nombre];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public string Nombre { get; init; } = string.Empty;
}
