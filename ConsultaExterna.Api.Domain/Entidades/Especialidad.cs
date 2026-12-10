using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Especialidad médica del catálogo propio.</summary>
public sealed class Especialidad : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna Nombre = new("nombre", DbType.String, Longitudes.NombreEspecialidad);
    }

    public static string Tabla => "especialidades";

    public static List<Columna> ColumnasDatos => [Columnas.Nombre];

    public Guid Clave { get; init; }

    public string Nombre { get; init; } = string.Empty;
}
