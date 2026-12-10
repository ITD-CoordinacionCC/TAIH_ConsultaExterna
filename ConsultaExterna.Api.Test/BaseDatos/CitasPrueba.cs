using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Citas sembradas. Cada prueba de los CU-05, CU-07, CU-08 y CU-09 usa sus propias citas, para que el orden
/// de ejecución no importe. Una cita que no está cancelada ocupa su espacio.
/// </summary>
public static class CitasPrueba
{
    private const string SinNombre = "Paciente de prueba";

    private static readonly DateOnly Reprogramacion = HorariosPrueba.FechaReprogramacion;
    private static readonly DateOnly Hoy = HorariosPrueba.FechaDisponibilidad;
    private static readonly DateOnly OtroDia = HorariosPrueba.FechaOtroDiaLlegada;
    private static readonly DateOnly OtroDiaAgenda = HorariosPrueba.FechaOtroDiaAgenda;

    /// <summary>Cita en el espacio del médico a esa fecha y hora; <c>Llegada</c> en UTC, o nula si no llegó.</summary>
    private sealed record CitaSembrada(
        string Medico,
        DateOnly Fecha,
        TimeOnly Hora,
        string Paciente,
        string Estado,
        string NombrePaciente = SinNombre,
        DateTimeOffset? Llegada = null);

    private static readonly List<CitaSembrada> Sembradas =
    [
        // CU-05: la médica de las reprogramaciones, el 2026-12-14.
        new(UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(8, 0), PacientesPrueba.ClaveConCitas, "Agendada"),
        new(UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(8, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        new(UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(9, 0), PacientesPrueba.ClaveConCitas, "EnEspera"),
        new(UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(9, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        new(UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(10, 30), PacientesPrueba.ClaveConCitas, "Agendada"),
        new(UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(12, 0), PacientesPrueba.ClaveListado, "Agendada"),
        new(UsuariosPrueba.MedicoReprogramacion, Reprogramacion, new(12, 30), PacientesPrueba.ClaveListado, "Cancelada"),

        // CU-07: el médico de las llegadas, hoy y el 2026-12-17.
        new(UsuariosPrueba.MedicoLlegada, Hoy, new(8, 0), PacientesPrueba.ClaveLlegada, "Agendada"),
        new(UsuariosPrueba.MedicoLlegada, Hoy, new(8, 30), PacientesPrueba.ClaveLlegada, "Agendada"),
        new(UsuariosPrueba.MedicoLlegada, Hoy, new(9, 0), PacientesPrueba.ClaveLlegada, "EnEspera"),
        new(UsuariosPrueba.MedicoLlegada, Hoy, new(10, 0), PacientesPrueba.ClaveListadoHoy, "Agendada"),
        new(UsuariosPrueba.MedicoLlegada, OtroDia, new(8, 0), PacientesPrueba.ClaveLlegada, "Agendada"),
        new(UsuariosPrueba.MedicoLlegada, OtroDia, new(8, 30), PacientesPrueba.ClaveListadoHoy, "Agendada"),

        // CU-08: la médica de la agenda, hoy y el 2026-12-18; sus citas solo se leen.
        new(UsuariosPrueba.MedicaAgendaDia, Hoy, new(8, 0), PacientesPrueba.ClaveAgenda, "Atendida", "Ana Ruiz Soto", new(2026, 12, 10, 13, 55, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaAgendaDia, Hoy, new(8, 30), PacientesPrueba.ClaveAgenda, "EnConsulta", "Beto Lara Gil", new(2026, 12, 10, 14, 25, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaAgendaDia, Hoy, new(9, 0), PacientesPrueba.ClaveAgenda, "EnEspera", "Carla Mena Paz", new(2026, 12, 10, 14, 50, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaAgendaDia, Hoy, new(9, 30), PacientesPrueba.ClaveAgenda, "Agendada", "Darío Vega Ruiz"),
        new(UsuariosPrueba.MedicaAgendaDia, Hoy, new(10, 0), PacientesPrueba.ClaveAgenda, "Cancelada", "Elsa Mora Rey"),
        new(UsuariosPrueba.MedicaAgendaDia, OtroDiaAgenda, new(8, 0), PacientesPrueba.ClaveAgenda, "Agendada", "Fabio Cruz Leal"),

        // CU-09: el médico de las consultas, hoy. La de las 09:30 ya tiene su consulta sembrada.
        new(UsuariosPrueba.MedicoConsulta, Hoy, new(8, 0), PacientesPrueba.ClaveConsultas, "EnEspera", "Nora Ibarra Cruz", new(2026, 12, 10, 14, 30, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicoConsulta, Hoy, new(8, 30), PacientesPrueba.ClaveConsultas, "EnEspera", "Óscar Paz Lima", new(2026, 12, 10, 14, 35, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicoConsulta, Hoy, new(9, 0), PacientesPrueba.ClaveConsultas, "Agendada", "Pía Rangel Sol"),
        new(UsuariosPrueba.MedicoConsulta, Hoy, new(9, 30), PacientesPrueba.ClaveConsultas, "EnConsulta", "Raúl Tena Mar", new(2026, 12, 10, 14, 40, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicoConsulta, Hoy, new(10, 0), PacientesPrueba.ClaveConsultas, "EnEspera", "Sofía Uribe Ley", new(2026, 12, 10, 14, 45, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicoConsulta, Hoy, new(10, 30), PacientesPrueba.ClaveConsultas, "EnEspera", "Tomás Vela Rey", new(2026, 12, 10, 14, 50, 0, TimeSpan.Zero)),
    ];

    /// <summary>Consulta ya abierta de la cita de las 09:30 del médico de las consultas, para el 409 del CU-09.</summary>
    private const string ConsultaSembrada =
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en) " +
        "SELECT ci.id, 'Subsecuente', 'Control', 'Sin cambios', 118, 76, 70, 15, 36.4, 98, 70.00, 165, 'Normal', 'Abierta', " +
        "TIMESTAMPTZ '2026-12-10 14:55Z' FROM citas ci JOIN espacios e ON e.id = ci.espacio_id " +
        "JOIN horarios_atencion h ON h.id = e.horario_id JOIN medicos m ON m.id = h.medico_id " +
        "JOIN usuarios u ON u.id = m.usuario_id WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora";

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var cita in Sembradas)
        {
            await using var comando = new NpgsqlCommand(
                "WITH cita AS (" +
                "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en) " +
                "SELECT e.id, @paciente, @nombre, 'Control', @estado, TIMESTAMPTZ '2026-12-01 10:00Z', @llegada " +
                "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
                "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
                "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora RETURNING espacio_id) " +
                "UPDATE espacios SET ocupado = @estado <> 'Cancelada' FROM cita WHERE espacios.id = cita.espacio_id",
                conexion);
            comando.Parameters.AddWithValue("paciente", Guid.Parse(cita.Paciente));
            comando.Parameters.AddWithValue("nombre", cita.NombrePaciente);
            comando.Parameters.AddWithValue("estado", cita.Estado);
            comando.Parameters.AddWithValue("llegada", NpgsqlTypes.NpgsqlDbType.TimestampTz, (object?)cita.Llegada ?? DBNull.Value);
            comando.Parameters.AddWithValue("medico", cita.Medico);
            comando.Parameters.AddWithValue("fecha", cita.Fecha);
            comando.Parameters.AddWithValue("hora", cita.Hora);
            await comando.ExecuteNonQueryAsync();
        }

        await using var consulta = new NpgsqlCommand(ConsultaSembrada, conexion);
        consulta.Parameters.AddWithValue("medico", UsuariosPrueba.MedicoConsulta);
        consulta.Parameters.AddWithValue("fecha", Hoy);
        consulta.Parameters.AddWithValue("hora", new TimeOnly(9, 30));
        await consulta.ExecuteNonQueryAsync();
    }
}
