using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Historial del paciente del CU-13. El 2026-12-09 el médico del historial le atendió diez citas,
/// de 08:00 a 12:30, cada una con su consulta cerrada, iniciada a la hora de la cita (UTC-6); la de
/// las 08:00 tiene el diagnóstico J00 principal. Hoy a las 10:00 la médica de las acciones
/// preventivas lo atiende en una consulta abierta, iniciada a las 16:05 UTC, con E11.9 principal e
/// I10 secundario. Nadie más registra nada en estas consultas.
/// </summary>
public static class HistorialPrueba
{
    private static readonly TimeOnly HoraAbierta = new(10, 0);

    private const string Uniones =
        "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
        "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
        "WHERE u.nombre = @medico AND h.fecha = @fecha";

    private const string Citas =
        "WITH cita AS (" +
        "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en) " +
        "SELECT e.id, @paciente, 'Iván Juárez Kuri', 'Control', @estado, TIMESTAMPTZ '2026-12-01 10:00Z' " +
        Uniones + " AND (CAST(@hora AS time) IS NULL OR e.hora_inicio = @hora) RETURNING espacio_id) " +
        "UPDATE espacios SET ocupado = true FROM cita WHERE espacios.id = cita.espacio_id";

    private const string Consultas =
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, " + ConsultasPrueba.ColumnasSembradas + ") " +
        "SELECT ci.id, 'Subsecuente', 'Control', 'Sin cambios', 118, 76, 70, 15, 36.4, 98, 70.00, 165, 'Normal', @estado, " +
        "COALESCE(@inicio, (h.fecha + e.hora_inicio + INTERVAL '6 hours') AT TIME ZONE 'UTC'), " + ConsultasPrueba.ValoresSembrados + " " +
        "FROM citas ci JOIN espacios e ON e.id = ci.espacio_id JOIN horarios_atencion h ON h.id = e.horario_id " +
        "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
        "WHERE u.nombre = @medico AND h.fecha = @fecha AND ci.clave_paciente = @paciente";

    private const string Diagnosticos =
        "INSERT INTO diagnosticos (consulta_id, cie10_id, tipo, certeza, registrado_en) " +
        "SELECT co.id, x.id, @tipo, 'Definitivo', co.inicio_en " +
        "FROM consultas co JOIN citas ci ON ci.id = co.cita_id JOIN cie10 x ON x.codigo = @codigo " +
        "WHERE ci.clave_paciente = @paciente AND co.inicio_en = @inicio";

    private static readonly List<(DateTimeOffset Inicio, string Codigo, string Tipo)> DiagnosticosSembrados =
    [
        (new(2026, 12, 9, 14, 0, 0, TimeSpan.Zero), "J00", "Principal"),
        (new(2026, 12, 10, 16, 5, 0, TimeSpan.Zero), "E11.9", "Principal"),
        (new(2026, 12, 10, 16, 5, 0, TimeSpan.Zero), "I10", "Secundario"),
    ];

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        await SembrarAsync(conexion, UsuariosPrueba.MedicoDelHistorial, HorariosPrueba.FechaHistorial, null, ("Atendida", "Cerrada", null));
        await SembrarAsync(
            conexion,
            UsuariosPrueba.MedicaPreventivas,
            HorariosPrueba.FechaDisponibilidad,
            HoraAbierta,
            ("EnConsulta", "Abierta", new DateTimeOffset(2026, 12, 10, 16, 5, 0, TimeSpan.Zero)));

        foreach (var (inicio, codigo, tipo) in DiagnosticosSembrados)
        {
            await using var diagnostico = new NpgsqlCommand(Diagnosticos, conexion);
            diagnostico.Parameters.AddWithValue("tipo", tipo);
            diagnostico.Parameters.AddWithValue("codigo", codigo);
            diagnostico.Parameters.AddWithValue("paciente", Guid.Parse(PacientesPrueba.ClaveHistorial));
            diagnostico.Parameters.AddWithValue("inicio", inicio);
            await diagnostico.ExecuteNonQueryAsync();
        }
    }

    /// <summary>Citas del paciente con el médico en la fecha (todas, o solo la de esa hora) y su consulta.</summary>
    private static async Task SembrarAsync(
        NpgsqlConnection conexion,
        string medico,
        DateOnly fecha,
        TimeOnly? hora,
        (string Cita, string Consulta, DateTimeOffset? Inicio) estados)
    {
        await using var citas = new NpgsqlCommand(Citas, conexion);
        AgregarComunes(citas, medico, fecha);
        citas.Parameters.AddWithValue("estado", estados.Cita);
        citas.Parameters.AddWithValue("hora", NpgsqlTypes.NpgsqlDbType.Time, (object?)hora ?? DBNull.Value);
        await citas.ExecuteNonQueryAsync();

        await using var consultas = new NpgsqlCommand(Consultas, conexion);
        AgregarComunes(consultas, medico, fecha);
        consultas.Parameters.AddWithValue("estado", estados.Consulta);
        consultas.Parameters.AddWithValue("inicio", NpgsqlTypes.NpgsqlDbType.TimestampTz, (object?)estados.Inicio ?? DBNull.Value);
        await consultas.ExecuteNonQueryAsync();
    }

    private static void AgregarComunes(NpgsqlCommand comando, string medico, DateOnly fecha)
    {
        comando.Parameters.AddWithValue("medico", medico);
        comando.Parameters.AddWithValue("fecha", fecha);
        comando.Parameters.AddWithValue("paciente", Guid.Parse(PacientesPrueba.ClaveHistorial));
    }
}
