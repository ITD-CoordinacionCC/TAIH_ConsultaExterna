using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Usuario del módulo o cuenta de servicio de otro módulo.</summary>
public sealed class Usuario : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna Clave = new("clave", DbType.Guid);
        public static readonly Columna NombreUsuario = new("nombre_usuario", DbType.String, Longitudes.NombreUsuario);
        public static readonly Columna ContrasenaHash = new("contrasena_hash", DbType.String, Longitudes.ContrasenaHash);
        public static readonly Columna Nombre = new("nombre", DbType.String, Longitudes.NombreCompleto);
        public static readonly Columna Rol = new("rol", DbType.String, Longitudes.Rol);
    }

    /// <summary>Parámetro con la contraseña en claro que se compara contra el hash.</summary>
    public static readonly Columna Contrasena = new("contrasena", DbType.String, Longitudes.Contrasena);

    public static string Tabla => "usuarios";

    /// <summary>Columnas que se leen en la entidad; el nombre de usuario y el hash nunca salen de la base.</summary>
    public static List<Columna> ColumnasDatos => [Columnas.Nombre, Columnas.Rol];

    public Guid Clave { get; init; }

    public string Nombre { get; init; } = string.Empty;

    public Rol Rol { get; init; }
}
