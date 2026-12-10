using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Consultas del cierre (CU-19). Hoy el médico del cierre atiende de 08:00 a 14:00 en el Consultorio
/// 9; cada cita tiene su consulta, iniciada a las 14:55 UTC (08:55 en Durango), y cada prueba usa la
/// suya. Todas están abiertas y tienen E11.9 principal, salvo la de las 08:30, sin diagnósticos, y la
/// de las 09:00, ya cerrada. La de las 08:00 es subsecuente y tiene además I10 secundario, nota de
/// evolución y una orientación; la de las 13:30 es de primera vez. De las 09:30 a las 12:30 cada
/// consulta es de un paciente con el que Expediente Clínico falla de una manera distinta.
/// </summary>
public static class CierrePrueba
{
    public const string Completa = "08:00";
    public const string SinPrincipal = "08:30";
    public const string Cerrada = "09:00";
    public const string SinExpediente = "09:30";
    public const string Fallecido = "10:00";
    public const string ConError = "10:30";
    public const string SinConexion = "11:00";
    public const string Lenta = "11:30";
    public const string Invalida = "12:00";
    public const string Nula = "12:30";
    public const string Rollback = "13:00";
    public const string PrimeraVez = "13:30";

    private const string Abierta = "Abierta";
    private const string Subsecuente = "Subsecuente";

    private static readonly List<(string Hora, string Paciente, string Estado, string Tipo)> Sembradas =
    [
        (Completa, PacientesPrueba.ClaveCierre, Abierta, Subsecuente),
        (SinPrincipal, PacientesPrueba.ClaveCierre, Abierta, Subsecuente),
        (Cerrada, PacientesPrueba.ClaveCierre, "Cerrada", Subsecuente),
        (SinExpediente, PacientesPrueba.ClaveSinExpediente, Abierta, Subsecuente),
        (Fallecido, PacientesPrueba.ClaveFallecido, Abierta, Subsecuente),
        (ConError, PacientesPrueba.ClaveExpedienteConError, Abierta, Subsecuente),
        (SinConexion, PacientesPrueba.ClaveExpedienteSinConexion, Abierta, Subsecuente),
        (Lenta, PacientesPrueba.ClaveExpedienteLento, Abierta, Subsecuente),
        (Invalida, PacientesPrueba.ClaveExpedienteInvalido, Abierta, Subsecuente),
        (Nula, PacientesPrueba.ClaveExpedienteNulo, Abierta, Subsecuente),
        (Rollback, PacientesPrueba.ClaveCierre, Abierta, Subsecuente),
        (PrimeraVez, PacientesPrueba.ClaveCierre, Abierta, "PrimeraVez"),
    ];

    private const string Espacio =
        "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
        "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
        "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora";

    private const string Sembrar =
        "WITH cita AS (" +
        "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en) " +
        "SELECT e.id, @paciente, 'Paciente del cierre', 'Control', " +
        "CASE WHEN @estado = 'Cerrada' THEN 'Atendida' ELSE 'EnConsulta' END, " +
        "TIMESTAMPTZ '2026-12-01 10:00Z', TIMESTAMPTZ '2026-12-10 14:50Z' " + Espacio + " RETURNING id, espacio_id), " +
        "ocupado AS (UPDATE espacios SET ocupado = true FROM cita WHERE espacios.id = cita.espacio_id) " +
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, " + ConsultasPrueba.ColumnasSembradas + ") " +
        "SELECT cita.id, @tipo, 'Control de glucosa', 'Sed y cansancio', 130, 85, 78, 16, 36.6, 97, 82.50, 170, " +
        "'Sin datos de alarma', @estado, TIMESTAMPTZ '2026-12-10 14:55Z', " + ConsultasPrueba.ValoresSembrados + " FROM cita";

    private const string DeLaConsulta =
        "FROM consultas co JOIN citas ci ON ci.id = co.cita_id WHERE ci.espacio_id = (SELECT e.id " + Espacio + ")";

    private const string Diagnostico =
        "INSERT INTO diagnosticos (consulta_id, cie10_id, tipo, certeza, registrado_en) " +
        "SELECT co.id, (SELECT id FROM cie10 WHERE codigo = @codigo), @tipo, @certeza, TIMESTAMPTZ '2026-12-10 14:58Z' " + DeLaConsulta;

    private const string Nota =
        "INSERT INTO notas_evolucion (consulta_id, evolucion, respuesta_tratamiento, ajuste_tratamiento, registrada_en) " +
        "SELECT co.id, 'Glucosa en ayuno mayor a la meta', 'SinCambios', 'Se aumenta la dosis de metformina', " +
        "TIMESTAMPTZ '2026-12-10 14:59Z' " + DeLaConsulta;

    private const string Accion =
        "INSERT INTO acciones_preventivas (consulta_id, tipo, descripcion, resultado, registrada_en) " +
        "SELECT co.id, 'Orientacion', 'Plan de alimentación', NULL, TIMESTAMPTZ '2026-12-10 14:59Z' " + DeLaConsulta;

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (hora, paciente, estado, tipo) in Sembradas)
        {
            await using var consulta = Comando(Sembrar, conexion, hora);
            consulta.Parameters.AddWithValue("paciente", Guid.Parse(paciente));
            consulta.Parameters.AddWithValue("estado", estado);
            consulta.Parameters.AddWithValue("tipo", tipo);
            await consulta.ExecuteNonQueryAsync();
            if (hora != SinPrincipal)
            {
                await DiagnosticarAsync(conexion, hora, ("E11.9", "Principal", "Definitivo"));
            }
        }

        await DiagnosticarAsync(conexion, Completa, ("I10", "Secundario", "Presuntivo"));
        await using var nota = Comando(Nota, conexion, Completa);
        await nota.ExecuteNonQueryAsync();
        await using var accion = Comando(Accion, conexion, Completa);
        await accion.ExecuteNonQueryAsync();
    }

    private static async Task DiagnosticarAsync(NpgsqlConnection conexion, string hora, (string Codigo, string Tipo, string Certeza) diagnostico)
    {
        await using var comando = Comando(Diagnostico, conexion, hora);
        comando.Parameters.AddWithValue("codigo", diagnostico.Codigo);
        comando.Parameters.AddWithValue("tipo", diagnostico.Tipo);
        comando.Parameters.AddWithValue("certeza", diagnostico.Certeza);
        await comando.ExecuteNonQueryAsync();
    }

    /// <summary>Comando sobre la cita de hoy del médico del cierre a esa hora.</summary>
    private static NpgsqlCommand Comando(string sql, NpgsqlConnection conexion, string hora)
    {
        var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("medico", UsuariosPrueba.MedicoDelCierre);
        comando.Parameters.AddWithValue("fecha", HorariosPrueba.FechaDisponibilidad);
        comando.Parameters.AddWithValue("hora", TimeOnly.Parse(hora, System.Globalization.CultureInfo.InvariantCulture));
        return comando;
    }
}
