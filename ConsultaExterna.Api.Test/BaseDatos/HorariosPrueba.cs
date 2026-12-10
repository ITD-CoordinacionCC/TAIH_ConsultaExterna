using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>Horario ya programado, contra el que se prueban los traslapes.</summary>
public static class HorariosPrueba
{
    public const string ConsultorioOcupado = "Consultorio 9";
    public static readonly DateOnly FechaOcupada = new(2026, 12, 15);

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        await using var comando = new NpgsqlCommand(
            "INSERT INTO horarios_atencion (medico_id, consultorio_id, fecha, hora_inicio, hora_fin, duracion_minutos) " +
            "SELECT m.id, c.id, @fecha, TIME '08:00', TIME '12:00', 30 " +
            "FROM medicos m JOIN usuarios u ON u.id = m.usuario_id, consultorios c " +
            "WHERE u.nombre = @medico AND c.nombre = @consultorio",
            conexion);
        comando.Parameters.AddWithValue("fecha", FechaOcupada);
        comando.Parameters.AddWithValue("medico", UsuariosPrueba.MedicoOcupado);
        comando.Parameters.AddWithValue("consultorio", ConsultorioOcupado);
        await comando.ExecuteNonQueryAsync();
    }
}
