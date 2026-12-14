using System.Collections.Concurrent;
using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Crea desde cero una base exclusiva de pruebas con los scripts de <c>database/scripts</c>.
/// <c>PRUEBAS_DB</c> apunta al servidor PostgreSQL 18 de pruebas, nunca a la base de desarrollo.
/// </summary>
public static class BaseDatosPruebas
{
    public const string VariableServidor = "PRUEBAS_DB";

    private static readonly ConcurrentDictionary<string, Lazy<Task<string>>> Bases = new();

    public static Task<string> PrepararAsync(string nombre) =>
        Bases.GetOrAdd(nombre, clave => new Lazy<Task<string>>(() => CrearAsync(clave))).Value;

    private static async Task<string> CrearAsync(string nombre)
    {
        var servidor = Environment.GetEnvironmentVariable(VariableServidor)
            ?? throw new InvalidOperationException(
                $"Define {VariableServidor} con la cadena de conexión de un PostgreSQL 18 de pruebas.");

        await using (var administracion = new NpgsqlConnection(servidor))
        {
            await administracion.OpenAsync();
            await EjecutarAsync(administracion, $"DROP DATABASE IF EXISTS \"{nombre}\" WITH (FORCE)");
            await EjecutarAsync(administracion, $"CREATE DATABASE \"{nombre}\"");
        }

        var cadena = new NpgsqlConnectionStringBuilder(servidor) { Database = nombre }.ConnectionString;
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        foreach (var script in Directory.EnumerateFiles(CarpetaScripts(), "*.sql").Order(StringComparer.Ordinal))
        {
            await EjecutarAsync(conexion, await File.ReadAllTextAsync(script));
        }

        await UsuariosPrueba.InsertarAsync(conexion);
        await HorariosPrueba.InsertarAsync(conexion);
        await CitasPrueba.InsertarAsync(conexion);
        await HistorialPrueba.InsertarAsync(conexion);
        await CierrePrueba.InsertarAsync(conexion);
        await HojaPrueba.InsertarAsync(conexion);
        await RecetaPrueba.InsertarAsync(conexion);
        await IndicadoresPrueba.InsertarAsync(conexion);
        await EstudioPrueba.InsertarAsync(conexion);
        await ReferenciaPrueba.InsertarAsync(conexion);
        await SolicitudesPrueba.InsertarAsync(conexion);
        return cadena;
    }

    private static async Task EjecutarAsync(NpgsqlConnection conexion, string sql)
    {
        await using var comando = new NpgsqlCommand(sql, conexion);
        await comando.ExecuteNonQueryAsync();
    }

    private static string CarpetaScripts()
    {
        var carpeta = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(carpeta.FullName, "database", "scripts")))
        {
            carpeta = carpeta.Parent ?? throw new DirectoryNotFoundException("No se encontró database/scripts.");
        }

        return Path.Combine(carpeta.FullName, "database", "scripts");
    }
}
