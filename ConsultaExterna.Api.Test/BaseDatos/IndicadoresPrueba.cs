using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Citas de los indicadores de oportunidad (CU-21), en noviembre de 2026, fechas que ningún otro dato
/// usa y que ya pasaron, así que ninguna prueba agenda en ellas. Las horas son UTC (Durango es UTC-6).
/// <list type="bullet">
/// <item>Pediatría, 2026-11-03: dos atendidas (esperas de 15 y 25 minutos), una cancelada y una que
/// no llegó; se agendaron con 7, 4, 2 y 1 días de anticipación. La de 4 días se agendó el
/// 2026-10-31 a las 05:30 UTC, que en hora local aún es el 2026-10-30.</item>
/// <item>Traumatología y Ortopedia, 2026-11-05: una atendida (espera de 7 minutos) y una cancelada,
/// con 30 y 1 días de anticipación.</item>
/// <item>Traumatología y Ortopedia, 2026-11-09: una cita a la que no llegó el paciente, agendada dos
/// días antes; sin consultas, su espera promedio no tiene datos.</item>
/// <item>Pediatría, 2026-11-10: una atendida (espera de 10 minutos), agendada un día antes; queda
/// fuera del rango de la primera semana.</item>
/// </list>
/// </summary>
public static class IndicadoresPrueba
{
    public static readonly DateOnly Pediatria = new(2026, 11, 3);
    public static readonly DateOnly Trauma = new(2026, 11, 5);
    public static readonly DateOnly SinAtender = new(2026, 11, 9);
    public static readonly DateOnly FueraDelRango = new(2026, 11, 10);

    private const string Atendida = "Atendida";
    private const string Cancelada = "Cancelada";
    private const string Agendada = "Agendada";

    private static readonly List<(string Medico, DateOnly Fecha, TimeOnly Hora, string Estado, string AgendadaEn, string? LlegadaEn, string? InicioEn)> Citas =
    [
        (UsuariosPrueba.MedicaIndicadoresPediatria, Pediatria, new(8, 0), Atendida, "2026-10-27 16:00Z", "2026-11-03 13:50Z", "2026-11-03 14:05Z"),
        (UsuariosPrueba.MedicaIndicadoresPediatria, Pediatria, new(8, 30), Atendida, "2026-10-31 05:30Z", "2026-11-03 14:20Z", "2026-11-03 14:45Z"),
        (UsuariosPrueba.MedicaIndicadoresPediatria, Pediatria, new(9, 0), Cancelada, "2026-11-01 18:00Z", null, null),
        (UsuariosPrueba.MedicaIndicadoresPediatria, Pediatria, new(9, 30), Agendada, "2026-11-02 15:00Z", null, null),
        (UsuariosPrueba.MedicoIndicadoresTraumaNombre, Trauma, new(8, 0), Atendida, "2026-10-06 17:00Z", "2026-11-05 13:55Z", "2026-11-05 14:02Z"),
        (UsuariosPrueba.MedicoIndicadoresTraumaNombre, Trauma, new(8, 30), Cancelada, "2026-11-04 20:00Z", null, null),
        (UsuariosPrueba.MedicoIndicadoresTraumaNombre, SinAtender, new(8, 0), Agendada, "2026-11-07 17:00Z", null, null),
        (UsuariosPrueba.MedicaIndicadoresPediatria, FueraDelRango, new(8, 0), Atendida, "2026-11-09 16:00Z", "2026-11-10 14:00Z", "2026-11-10 14:10Z"),
    ];

    private const string SembrarCita =
        "WITH cita AS (" +
        "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en, motivo_cancelacion, cancelada_en) " +
        "SELECT e.id, gen_random_uuid(), 'Paciente de los indicadores', 'Control', @estado, @agendada::timestamptz, @llegada::timestamptz, " +
        "CASE WHEN @estado = 'Cancelada' THEN 'Sembrada' END, CASE WHEN @estado = 'Cancelada' THEN @agendada::timestamptz END " +
        "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
        "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
        "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora RETURNING id, espacio_id), " +
        "ocupado AS (UPDATE espacios SET ocupado = @estado <> 'Cancelada' FROM cita WHERE espacios.id = cita.espacio_id) " +
        "SELECT id FROM cita";

    private const string SembrarConsulta =
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, " + ConsultasPrueba.ColumnasSembradas + ") " +
        "VALUES (@cita, 'PrimeraVez', 'Control', 'Sin molestias', 110, 70, 80, 18, 36.6, 98, 20.00, 110, " +
        "'Sin datos de alarma', @estado, @inicio::timestamptz, " + ConsultasPrueba.ValoresSembrados + ")";

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var cita in Citas)
        {
            long citaId;
            await using (var comando = new NpgsqlCommand(SembrarCita, conexion))
            {
                comando.Parameters.AddWithValue("medico", cita.Medico);
                comando.Parameters.AddWithValue("fecha", cita.Fecha);
                comando.Parameters.AddWithValue("hora", cita.Hora);
                comando.Parameters.AddWithValue("estado", cita.Estado);
                comando.Parameters.AddWithValue("agendada", cita.AgendadaEn);
                comando.Parameters.AddWithValue("llegada", (object?)cita.LlegadaEn ?? DBNull.Value);
                citaId = (long)(await comando.ExecuteScalarAsync())!;
            }

            if (cita.InicioEn is not null)
            {
                await using var consulta = new NpgsqlCommand(SembrarConsulta, conexion);
                consulta.Parameters.AddWithValue("cita", citaId);
                consulta.Parameters.AddWithValue("estado", "Cerrada");
                consulta.Parameters.AddWithValue("inicio", cita.InicioEn);
                await consulta.ExecuteNonQueryAsync();
            }
        }
    }
}
