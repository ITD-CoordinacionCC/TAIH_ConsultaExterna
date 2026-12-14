using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Citas sembradas. Cada prueba de los CU-05 a CU-12 usa sus propias citas, para que el orden
/// de ejecución no importe. Una cita que no está cancelada ocupa su espacio.
/// </summary>
public static class CitasPrueba
{
    private const string SinNombre = "Paciente de prueba";

    private static readonly DateOnly Reprogramacion = HorariosPrueba.FechaReprogramacion;
    private static readonly DateOnly Hoy = HorariosPrueba.FechaDisponibilidad;
    private static readonly DateOnly OtroDia = HorariosPrueba.FechaOtroDiaLlegada;
    private static readonly DateOnly OtroDiaAgenda = HorariosPrueba.FechaOtroDiaAgenda;
    private static readonly DateOnly Cancelacion = HorariosPrueba.FechaCancelacion;
    private static readonly DateOnly Solicitudes = HorariosPrueba.FechaSolicitudes;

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

        // CU-06: el médico de las cancelaciones, el 2026-12-16. Cada prueba usa su propia cita.
        new(UsuariosPrueba.MedicoDeCancelaciones, Cancelacion, new(8, 0), PacientesPrueba.ClaveCancelacion, "Agendada"),
        new(UsuariosPrueba.MedicoDeCancelaciones, Cancelacion, new(8, 30), PacientesPrueba.ClaveCancelacion, "Agendada"),
        new(UsuariosPrueba.MedicoDeCancelaciones, Cancelacion, new(9, 0), PacientesPrueba.ClaveCancelacion, "EnEspera"),
        new(UsuariosPrueba.MedicoDeCancelaciones, Cancelacion, new(9, 30), PacientesPrueba.ClaveCancelacion, "Agendada"),
        new(UsuariosPrueba.MedicoDeCancelaciones, Cancelacion, new(10, 0), PacientesPrueba.ClaveCancelacion, "Agendada"),

        // CU-07: el médico de las llegadas, hoy y el 2026-12-17.
        new(UsuariosPrueba.MedicoLlegada, Hoy, new(8, 0), PacientesPrueba.ClaveLlegada, "Agendada"),
        new(UsuariosPrueba.MedicoLlegada, Hoy, new(8, 30), PacientesPrueba.ClaveLlegada, "Agendada"),
        new(UsuariosPrueba.MedicoLlegada, Hoy, new(9, 0), PacientesPrueba.ClaveLlegada, "EnEspera"),
        new(UsuariosPrueba.MedicoLlegada, Hoy, new(10, 0), PacientesPrueba.ClaveListadoHoy, "Agendada"),
        new(UsuariosPrueba.MedicoLlegada, OtroDia, new(8, 0), PacientesPrueba.ClaveLlegada, "Agendada"),
        new(UsuariosPrueba.MedicoLlegada, OtroDia, new(8, 30), PacientesPrueba.ClaveListadoHoy, "Agendada"),

        // REC-003: el médico de las solicitudes, el 2026-12-23. Atienden las solicitudes programada y cancelada.
        new(UsuariosPrueba.MedicoDeLasSolicitudes, Solicitudes, new(8, 0), PacientesPrueba.ClaveVigente, "Agendada"),
        new(UsuariosPrueba.MedicoDeLasSolicitudes, Solicitudes, new(8, 30), PacientesPrueba.ClaveVigente, "Cancelada"),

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

        // CU-10: el médico de los diagnósticos, hoy. Cada cita tiene su consulta sembrada.
        new(UsuariosPrueba.MedicoDiagnostico, Hoy, new(8, 0), PacientesPrueba.ClaveDiagnosticos, "EnConsulta", "Uriel Arce Pino", new(2026, 12, 10, 13, 50, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicoDiagnostico, Hoy, new(8, 30), PacientesPrueba.ClaveDiagnosticos, "EnConsulta", "Vera Blanco Ruiz", new(2026, 12, 10, 14, 20, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicoDiagnostico, Hoy, new(9, 0), PacientesPrueba.ClaveDiagnosticos, "Atendida", "Walter Cano Gil", new(2026, 12, 10, 14, 25, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicoDiagnostico, Hoy, new(9, 30), PacientesPrueba.ClaveDiagnosticos, "EnConsulta", "Ximena Duarte Paz", new(2026, 12, 10, 14, 45, 0, TimeSpan.Zero)),

        // CU-11: la médica de las notas de evolución, hoy. Cada cita tiene su consulta sembrada.
        new(UsuariosPrueba.MedicaNotas, Hoy, new(8, 0), PacientesPrueba.ClaveNotas, "EnConsulta", "Abel Guzmán Ríos", new(2026, 12, 10, 13, 50, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaNotas, Hoy, new(8, 30), PacientesPrueba.ClaveNotas, "EnConsulta", "Berta Haro Luna", new(2026, 12, 10, 14, 20, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaNotas, Hoy, new(9, 0), PacientesPrueba.ClaveNotas, "Atendida", "César Islas Mora", new(2026, 12, 10, 14, 25, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaNotas, Hoy, new(9, 30), PacientesPrueba.ClaveNotas, "EnConsulta", "Diana Juárez Nieto", new(2026, 12, 10, 14, 45, 0, TimeSpan.Zero)),

        // CU-12: la médica de las acciones preventivas, hoy. Cada cita tiene su consulta sembrada.
        new(UsuariosPrueba.MedicaPreventivas, Hoy, new(8, 0), PacientesPrueba.ClavePreventivas, "EnConsulta", "Elsa Fierro Vega", new(2026, 12, 10, 13, 50, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaPreventivas, Hoy, new(8, 30), PacientesPrueba.ClavePreventivas, "EnConsulta", "Fausto Gil Ochoa", new(2026, 12, 10, 14, 20, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaPreventivas, Hoy, new(9, 0), PacientesPrueba.ClavePreventivas, "Atendida", "Gloria Haro Pinto", new(2026, 12, 10, 14, 25, 0, TimeSpan.Zero)),
        new(UsuariosPrueba.MedicaPreventivas, Hoy, new(9, 30), PacientesPrueba.ClavePreventivas, "EnConsulta", "Héctor Ibarra Sosa", new(2026, 12, 10, 14, 45, 0, TimeSpan.Zero)),
    ];

    /// <summary>
    /// Consultas sembradas: la de las 09:30 del médico de las consultas, para el 409 del CU-09; la
    /// cerrada de la cita atendida y la abierta de la cita en consulta de la médica de la agenda; y
    /// una por cita del médico de los diagnósticos (CU-10), de la médica de las notas (CU-11) y de la
    /// médica de las acciones preventivas (CU-12),
    /// cerrada la de su cita atendida. Todas son subsecuentes, salvo la de las 08:30 de la médica de
    /// las notas.
    /// </summary>
    private static readonly List<(string Medico, TimeOnly Hora, string Estado, string Tipo)> Consultas =
    [
        (UsuariosPrueba.MedicoConsulta, new(9, 30), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicaAgendaDia, new(8, 0), "Cerrada", Subsecuente),
        (UsuariosPrueba.MedicaAgendaDia, new(8, 30), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicoDiagnostico, new(8, 0), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicoDiagnostico, new(8, 30), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicoDiagnostico, new(9, 0), "Cerrada", Subsecuente),
        (UsuariosPrueba.MedicoDiagnostico, new(9, 30), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicaNotas, new(8, 0), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicaNotas, new(8, 30), "Abierta", "PrimeraVez"),
        (UsuariosPrueba.MedicaNotas, new(9, 0), "Cerrada", Subsecuente),
        (UsuariosPrueba.MedicaNotas, new(9, 30), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicaPreventivas, new(8, 0), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicaPreventivas, new(8, 30), "Abierta", Subsecuente),
        (UsuariosPrueba.MedicaPreventivas, new(9, 0), "Cerrada", Subsecuente),
        (UsuariosPrueba.MedicaPreventivas, new(9, 30), "Abierta", Subsecuente),
    ];

    private const string Subsecuente = "Subsecuente";

    /// <summary>La consulta de las 09:30 de la médica de las notas ya tiene su nota de evolución.</summary>
    private static readonly TimeOnly ConNota = new(9, 30);

    private const string NotaSembrada =
        "INSERT INTO notas_evolucion (consulta_id, evolucion, respuesta_tratamiento, ajuste_tratamiento, registrada_en) " +
        "SELECT co.id, 'Glucosa estable', 'Mejoria', 'Sin ajuste', TIMESTAMPTZ '2026-12-10 14:58Z' " +
        "FROM consultas co WHERE co.cita_id = (SELECT ci.id " + UnionesCita + ")";

    /// <summary>Las consultas de las 08:30 y 09:30 del médico de los diagnósticos ya tienen diagnóstico principal.</summary>
    private static readonly List<TimeOnly> ConPrincipal = [new(8, 30), new(9, 30)];

    private const string UnionesCita =
        "FROM citas ci JOIN espacios e ON e.id = ci.espacio_id " +
        "JOIN horarios_atencion h ON h.id = e.horario_id JOIN medicos m ON m.id = h.medico_id " +
        "JOIN usuarios u ON u.id = m.usuario_id WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora";

    private const string DiagnosticoSembrado =
        "INSERT INTO diagnosticos (consulta_id, cie10_id, tipo, certeza, registrado_en) " +
        "SELECT co.id, x.id, 'Principal', 'Definitivo', TIMESTAMPTZ '2026-12-10 14:58Z' " +
        "FROM consultas co JOIN cie10 x ON x.codigo = 'E11.9' WHERE co.cita_id = (SELECT ci.id " + UnionesCita + ")";

    private const string ConsultaSembrada =
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, " + ConsultasPrueba.ColumnasSembradas + ") " +
        "SELECT ci.id, @tipo, 'Control', 'Sin cambios', 118, 76, 70, 15, 36.4, 98, 70.00, 165, 'Normal', @estado, " +
        "TIMESTAMPTZ '2026-12-10 14:55Z', " + ConsultasPrueba.ValoresSembrados + " " + UnionesCita;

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

        foreach (var (medico, hora, estado, tipo) in Consultas)
        {
            await using var consulta = new NpgsqlCommand(ConsultaSembrada, conexion);
            consulta.Parameters.AddWithValue("estado", estado);
            consulta.Parameters.AddWithValue("tipo", tipo);
            await EjecutarEnCitaAsync(consulta, medico, hora);
        }

        foreach (var hora in ConPrincipal)
        {
            await using var diagnostico = new NpgsqlCommand(DiagnosticoSembrado, conexion);
            await EjecutarEnCitaAsync(diagnostico, UsuariosPrueba.MedicoDiagnostico, hora);
        }

        await using var nota = new NpgsqlCommand(NotaSembrada, conexion);
        await EjecutarEnCitaAsync(nota, UsuariosPrueba.MedicaNotas, ConNota);
    }

    /// <summary>Ejecuta el comando sobre la cita de hoy del médico a esa hora.</summary>
    private static async Task EjecutarEnCitaAsync(NpgsqlCommand comando, string medico, TimeOnly hora)
    {
        comando.Parameters.AddWithValue("medico", medico);
        comando.Parameters.AddWithValue("fecha", Hoy);
        comando.Parameters.AddWithValue("hora", hora);
        await comando.ExecuteNonQueryAsync();
    }
}
