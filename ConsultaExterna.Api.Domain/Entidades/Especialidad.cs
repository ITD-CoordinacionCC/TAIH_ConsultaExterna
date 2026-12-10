using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Especialidad médica del catálogo propio.</summary>
public static class Especialidad
{
    public const string Tabla = "especialidades";

    public static class Columnas
    {
        public static readonly Columna Nombre = new("nombre", DbType.String, Longitudes.NombreEspecialidad);
    }
}
