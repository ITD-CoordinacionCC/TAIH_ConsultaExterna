using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Citas sembradas. Cada prueba de los CU-05 y CU-07 usa su propia cita, para que el orden de
/// ejecución no importe. Una cita que no está cancelada ocupa su espacio.
/// </summary>
public static class CitasPrueba
{
    private static readonly DateOnly Reprogramacion = HorariosPrueba.FechaReprogramacion;
    private static readonly DateOnly Hoy = HorariosPrueba.FechaDisponibilidad;
    private static readonly DateOnly OtroDia = HorariosPrueba.FechaOtroDiaLlegada;

    private static readonly List<(string Medico, DateOnly Fecha, TimeOnly Hora, string Paciente, string Estado)> Sembradas =
    [
        // CU-05: la médica de las reprogramaciones, el 2026-12-14.
        (UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(8, 0), PacientesPrueba.ClaveConCitas, "Agendada"),
        (UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(8, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        (UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(9, 0), PacientesPrueba.ClaveConCitas, "EnEspera"),
        (UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(9, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        (UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(10, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        (UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(12, 0), PacientesPrueba.ClaveListado, "Agendada"),
        (UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(12, 30), PacientesPrueba.ClaveListado, "Cancelada"),

        // CU-07: el médico de las llegadas, hoy y el 2026-12-17.
        (UsuariosPrueba.MedicoLlegada, Hoy, new(8, 0), PacientesPrueba.ClaveLlegada, "Agendada"),
        (UsuariosPrueba.MedicoLlegada, Hoy, new(8, 30), PacientesPrueba.ClaveLlegada, "Agendada"),
        (UsuariosPrueba.MedicoLlegada, Hoy, new(9, 0), PacientesPrueba.ClaveLlegada, "EnEspera"),
        (UsuariosPrueba.MedicoLlegada, Hoy, new(10, 0), PacientesPrueba.ClaveListadoHoy, "Agendada"),
        (UsuariosPrueba.MedicoLlegada, OtroDia, new(8, 0), PacientesPrueba.ClaveLlegada, "Agendada"),
        (UsuariosPrueba.MedicoLlegada, OtroDia, new(8, 30), PacientesPrueba.ClaveListadoHoy, "Agendada"),
    ];

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (medico, fecha, hora, paciente, estado) in Sembradas)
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
            comando.Parameters.AddWithValue("medico", medico);
            comando.Parameters.AddWithValue("fecha", fecha);
            comando.Parameters.AddWithValue("hora", hora);
            await comando.ExecuteNonQueryAsync();
        }
    }
}
