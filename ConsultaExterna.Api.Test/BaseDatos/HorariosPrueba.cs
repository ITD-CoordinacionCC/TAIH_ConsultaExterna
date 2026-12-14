using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>Horarios ya programados: contra ellos se prueban los traslapes y la disponibilidad.</summary>
public static class HorariosPrueba
{
    public const string ConsultorioOcupado = "Consultorio 9";
    public static readonly DateOnly FechaOcupada = new(2026, 12, 15);

    /// <summary>
    /// El 2026-12-10, cuando el reloj de las pruebas marca las 09:00, Traumatología tiene espacios
    /// vencidos (08:00 a 09:00), uno ocupado (09:30) y tres libres (10:00, 10:30 y 11:00).
    /// </summary>
    public static readonly DateOnly FechaDisponibilidad = new(2026, 12, 10);

    public static readonly TimeOnly HoraOcupada = new(9, 30);

    /// <summary>
    /// El 2026-12-11 el médico de las citas atiende de 08:00 a 12:00 en el Consultorio 10, con
    /// espacios de 30 minutos; el de 08:30 ya está ocupado. Cada prueba del CU-04 usa su propio espacio.
    /// </summary>
    public static readonly DateOnly FechaCitas = new(2026, 12, 11);

    public static readonly TimeOnly HoraCitaOcupada = new(8, 30);

    /// <summary>
    /// El 2026-12-14 la médica de las reprogramaciones atiende de 08:00 a 13:00 en el Consultorio 8,
    /// con espacios de 30 minutos. Ninguno empieza ocupado (las 13:00 quedan fuera del horario): los
    /// ocupan las citas de <see cref="CitasPrueba"/>.
    /// </summary>
    public static readonly DateOnly FechaReprogramacion = new(2026, 12, 14);

    /// <summary>
    /// El médico de las llegadas atiende hoy, 2026-12-10, y el 2026-12-17, de 08:00 a 12:00 en el
    /// Consultorio 3, con espacios de 30 minutos que ocupan las citas de <see cref="CitasPrueba"/>.
    /// </summary>
    public static readonly DateOnly FechaOtroDiaLlegada = new(2026, 12, 17);

    /// <summary>
    /// La médica de la agenda atiende hoy, 2026-12-10, y el 2026-12-18, de 08:00 a 12:00 en el
    /// Consultorio 4, con espacios de 30 minutos que ocupan las citas de <see cref="CitasPrueba"/>.
    /// </summary>
    public static readonly DateOnly FechaOtroDiaAgenda = new(2026, 12, 18);

    /// <summary>
    /// El médico del historial atendió el 2026-12-09, de 08:00 a 13:00 en el Consultorio 2, con
    /// espacios de 30 minutos que ocupan las citas de <see cref="HistorialPrueba"/>.
    /// </summary>
    public static readonly DateOnly FechaHistorial = new(2026, 12, 9);

    /// <summary>
    /// El médico de las cancelaciones atiende el 2026-12-16, de 08:00 a 12:00 en el Consultorio 5, con
    /// espacios de 30 minutos que ocupan las citas de <see cref="CitasPrueba"/>.
    /// </summary>
    public static readonly DateOnly FechaCancelacion = new(2026, 12, 16);

    /// <summary>
    /// El 2026-12-23 el médico de las solicitudes de cita (REC-003), de Medicina Interna, atiende de 08:00
    /// a 12:00 en el Consultorio 6, con espacios de 30 minutos que ocupan las citas de <see cref="CitasPrueba"/>.
    /// </summary>
    public static readonly DateOnly FechaSolicitudes = new(2026, 12, 23);

    private static readonly List<(string Medico, string Consultorio, DateOnly Fecha, TimeOnly Inicio, TimeOnly Fin, int Duracion, TimeOnly Ocupada)> ConEspacios =
    [
        (UsuariosPrueba.MedicoTraumaManana, "Consultorio 6", FechaDisponibilidad, new(8, 0), new(11, 0), 30, HoraOcupada),
        (UsuariosPrueba.MedicoTraumaTarde, "Consultorio 7", FechaDisponibilidad, new(11, 0), new(12, 0), 60, HoraOcupada),
        (UsuariosPrueba.MedicoCitas, "Consultorio 10", FechaCitas, new(8, 0), new(12, 0), 30, HoraCitaOcupada),
        (UsuariosPrueba.MedicoReprogramacion, "Consultorio 8", FechaReprogramacion, new(8, 0), new(13, 0), 30, new(13, 0)),
        (UsuariosPrueba.MedicoLlegada, "Consultorio 3", FechaDisponibilidad, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicoLlegada, "Consultorio 3", FechaOtroDiaLlegada, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicaAgendaDia, "Consultorio 4", FechaDisponibilidad, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicaAgendaDia, "Consultorio 4", FechaOtroDiaAgenda, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicoConsulta, "Consultorio 5", FechaDisponibilidad, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicoDiagnostico, "Consultorio 2", FechaDisponibilidad, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicaNotas, "Consultorio 1", FechaDisponibilidad, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicaPreventivas, "Consultorio 8", FechaDisponibilidad, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicoDelHistorial, "Consultorio 2", FechaHistorial, new(8, 0), new(13, 0), 30, new(13, 0)),
        (UsuariosPrueba.MedicoDeCancelaciones, "Consultorio 5", FechaCancelacion, new(8, 0), new(12, 0), 30, new(12, 0)),
        (UsuariosPrueba.MedicoDelCierre, "Consultorio 9", FechaDisponibilidad, new(8, 0), new(14, 0), 30, new(14, 0)),
        (UsuariosPrueba.MedicaDeLaHoja, "Consultorio 10", FechaDisponibilidad, new(8, 0), new(10, 0), 30, new(10, 0)),
        (UsuariosPrueba.MedicaIndicadoresPediatria, "Consultorio 1", IndicadoresPrueba.Pediatria, new(8, 0), new(10, 0), 30, new(10, 0)),
        (UsuariosPrueba.MedicaIndicadoresPediatria, "Consultorio 1", IndicadoresPrueba.FueraDelRango, new(8, 0), new(9, 0), 30, new(9, 0)),
        (UsuariosPrueba.MedicoIndicadoresTraumaNombre, "Consultorio 2", IndicadoresPrueba.Trauma, new(8, 0), new(9, 0), 30, new(9, 0)),
        (UsuariosPrueba.MedicoIndicadoresTraumaNombre, "Consultorio 2", IndicadoresPrueba.SinAtender, new(8, 0), new(9, 0), 30, new(9, 0)),
        (UsuariosPrueba.MedicoDeLaReceta, "Consultorio 10", FechaDisponibilidad, new(10, 0), new(15, 0), 30, new(15, 0)),
        (UsuariosPrueba.MedicoDelEstudio, "Consultorio 1", FechaDisponibilidad, new(12, 0), new(15, 30), 30, new(15, 30)),
        (UsuariosPrueba.MedicoDeLaReferencia, "Consultorio 2", FechaDisponibilidad, new(12, 0), new(16, 30), 30, new(16, 30)),
        (UsuariosPrueba.MedicoDeLasSolicitudes, "Consultorio 6", FechaSolicitudes, new(8, 0), new(12, 0), 30, new(12, 0)),
    ];

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        await using (var comando = new NpgsqlCommand(
            "INSERT INTO horarios_atencion (medico_id, consultorio_id, fecha, hora_inicio, hora_fin, duracion_minutos) " +
            "SELECT m.id, c.id, @fecha, TIME '08:00', TIME '12:00', 30 " +
            "FROM medicos m JOIN usuarios u ON u.id = m.usuario_id, consultorios c " +
            "WHERE u.nombre = @medico AND c.nombre = @consultorio",
            conexion))
        {
            comando.Parameters.AddWithValue("fecha", FechaOcupada);
            comando.Parameters.AddWithValue("medico", UsuariosPrueba.MedicoOcupado);
            comando.Parameters.AddWithValue("consultorio", ConsultorioOcupado);
            await comando.ExecuteNonQueryAsync();
        }

        foreach (var (medico, consultorio, fecha, inicio, fin, duracion, ocupada) in ConEspacios)
        {
            await using var comando = new NpgsqlCommand(
                "WITH horario AS (" +
                "INSERT INTO horarios_atencion (medico_id, consultorio_id, fecha, hora_inicio, hora_fin, duracion_minutos) " +
                "SELECT m.id, c.id, @fecha, @inicio, @fin, @duracion " +
                "FROM medicos m JOIN usuarios u ON u.id = m.usuario_id, consultorios c " +
                "WHERE u.nombre = @medico AND c.nombre = @consultorio RETURNING id) " +
                "INSERT INTO espacios (horario_id, hora_inicio, hora_fin, ocupado) " +
                "SELECT horario.id, inicio::time, (inicio + make_interval(mins => @duracion))::time, inicio::time = @ocupada " +
                "FROM horario, generate_series(DATE '2000-01-01' + @inicio, " +
                "DATE '2000-01-01' + @fin - make_interval(mins => @duracion), make_interval(mins => @duracion)) AS inicio",
                conexion);
            comando.Parameters.AddWithValue("fecha", fecha);
            comando.Parameters.AddWithValue("inicio", inicio);
            comando.Parameters.AddWithValue("fin", fin);
            comando.Parameters.AddWithValue("duracion", duracion);
            comando.Parameters.AddWithValue("medico", medico);
            comando.Parameters.AddWithValue("consultorio", consultorio);
            comando.Parameters.AddWithValue("ocupada", ocupada);
            await comando.ExecuteNonQueryAsync();
        }
    }
}
