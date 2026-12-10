using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>Lecturas directas a la base de pruebas para revisar qué se guardó.</summary>
public static class ConsultasPrueba
{
    public static Task<long> ContarHorariosAsync(string cadena, DateOnly fecha) =>
        ContarAsync(cadena, "SELECT count(*) FROM horarios_atencion WHERE fecha = @fecha", ("fecha", fecha));

    public static Task<long> ContarEspaciosAsync(string cadena, DateOnly fecha) =>
        ContarAsync(
            cadena,
            "SELECT count(*) FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id WHERE h.fecha = @fecha",
            ("fecha", fecha));

    public static Task<long> ContarEspaciosAsync(string cadena, List<Guid> claves) =>
        ContarAsync(cadena, "SELECT count(*) FROM espacios WHERE clave = ANY(@claves)", ("claves", claves.ToArray()));

    private static async Task<long> ContarAsync(string cadena, string sql, (string Nombre, object Valor) parametro)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
        return (long)(await comando.ExecuteScalarAsync())!;
    }
}
