using ConsultaExterna.Api.Domain.Enums;
using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>Un usuario por escenario, para que el orden de ejecución no importe.</summary>
public static class UsuariosPrueba
{
    public const string Contrasena = "Contrasena.Pruebas.2026";
    public const string ContrasenaIncorrecta = "contrasena-incorrecta";
    public const string NoExiste = "usuario.inexistente";

    public const string MedicoToken = "medico.token";
    public const string ServicioToken = "servicio.token";
    public const string RecepcionIncorrecta = "recepcion.incorrecta";
    public const string JefeLimite = "jefe.limite";
    public const string MedicoSinBaseDatos = "medico.sin.base";

    public const string RecepcionWeb = "recepcion.web";
    public const string MedicoWebIncorrecta = "medico.web.incorrecta";
    public const string JefeWebCerrarSesion = "jefe.web.cerrar";

    public const string NombreMedicoToken = "Laura Méndez Ruiz";
    public const string NombreServicioToken = "Farmacia";
    public const string NombreRecepcionWeb = "Rosa Torres Gil";

    private static readonly List<(string Usuario, Rol Rol, string Nombre)> Usuarios =
    [
        (MedicoToken, Rol.Medico, NombreMedicoToken),
        (ServicioToken, Rol.ServicioExterno, NombreServicioToken),
        (RecepcionIncorrecta, Rol.Recepcion, "Carmen Díaz Luna"),
        (JefeLimite, Rol.JefeServicio, "Jorge Salas Peña"),
        (RecepcionWeb, Rol.Recepcion, NombreRecepcionWeb),
        (MedicoWebIncorrecta, Rol.Medico, "Ana Ríos Cano"),
        (JefeWebCerrarSesion, Rol.JefeServicio, "Luis Vega Mora"),
    ];

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (usuario, rol, nombre) in Usuarios)
        {
            await using var comando = new NpgsqlCommand(
                "INSERT INTO usuarios (nombre_usuario, contrasena_hash, nombre, rol) " +
                "VALUES (@usuario, crypt(@contrasena, gen_salt('bf', 4)), @nombre, @rol)",
                conexion);
            comando.Parameters.AddWithValue("usuario", usuario);
            comando.Parameters.AddWithValue("contrasena", Contrasena);
            comando.Parameters.AddWithValue("nombre", nombre);
            comando.Parameters.AddWithValue("rol", rol.ToString());
            await comando.ExecuteNonQueryAsync();
        }
    }
}
