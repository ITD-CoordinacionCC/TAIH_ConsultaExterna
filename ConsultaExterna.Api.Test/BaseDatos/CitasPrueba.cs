using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Citas sembradas en los espacios de la médica de las reprogramaciones del 2026-12-14. Cada prueba
/// del CU-05 mueve su propia cita, para que el orden de ejecución no importe. Una cita que no está
/// cancelada ocupa su espacio.
/// </summary>
public static class CitasPrueba
{
    private static readonly List<(TimeOnly Hora, string Paciente, string Estado)> Sembradas =
    [
        (new(8, 0), PacientesPrueba.ClaveConCitas, "Agendada"),
        (new(8, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        (new(9, 0), PacientesPrueba.ClaveConCitas, "EnEspera"),
        (new(9, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        (new(10, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        (new(12, 0), PacientesPrueba.ClaveListado, "Agendada"),
        (new(12, 30), PacientesPrueba.ClaveListado, "Cancelada"),
    ];

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (hora, paciente, estado) in Sembradas)
        {
            await using var comando = new NpgsqlCommand(
                "WITH cita AS (" +
                "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en) " +
                "SELECT e.id, @paciente, 'Paciente de prueba', 'Control', @estado, TIMESTAMPTZ '2026-12-01 10:00Z' " +
                "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
                "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
                "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora RETURNING espacio_id) " +
                "UPDATE espacios SET ocupado = @estado <> 'Cancelada' FROM cita WHERE espacios.id = cita.espacio_id",
                conexion);
            comando.Parameters.AddWithValue("paciente", Guid.Parse(paciente));
            comando.Parameters.AddWithValue("estado", estado);
            comando.Parameters.AddWithValue("medico", UsuariosPrueba.MedicoReprogramacion);
            comando.Parameters.AddWithValue("fecha", HorariosPrueba.FechaReprogramacion);
            comando.Parameters.AddWithValue("hora", hora);
            await comando.ExecuteNonQueryAsync();
        }
    }
}
