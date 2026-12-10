using System.Globalization;
using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Consultas de la hoja de indicaciones (CU-20). Hoy la médica de la hoja, cardióloga, atiende de
/// 08:00 a 10:00 en el Consultorio 10; cada cita tiene su consulta, iniciada a las 14:55 UTC. La de
/// las 08:00 está cerrada con plan, fecha de seguimiento, I10 principal y E11.9 secundario; la de las
/// 08:30, cerrada sin fecha de seguimiento y con E11.9 principal; la de las 09:00 sigue abierta.
/// </summary>
public static class HojaPrueba
{
    public const string Completa = "08:00";
    public const string SinSeguimiento = "08:30";
    public const string Abierta = "09:00";

    public const string Paciente = "Lucía Mendoza Rivas";
    public const string PlanCompleta = "Dieta baja en sal y caminar 30 minutos diarios";
    public const string PlanSinSeguimiento = "Reposo relativo";
    public const string Seguimiento = "2027-01-10";

    private const string Cerrada = "Cerrada";

    private static readonly List<(string Hora, string Estado, string? Plan, string? Seguimiento)> Sembradas =
    [
        (Completa, Cerrada, PlanCompleta, Seguimiento),
        (SinSeguimiento, Cerrada, PlanSinSeguimiento, null),
        (Abierta, "Abierta", null, null),
    ];

    private const string Espacio =
        "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
        "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
        "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora";

    private const string Sembrar =
        "WITH cita AS (" +
        "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en) " +
        "SELECT e.id, @paciente, @nombre, 'Control', " +
        "CASE WHEN @estado = 'Cerrada' THEN 'Atendida' ELSE 'EnConsulta' END, " +
        "TIMESTAMPTZ '2026-12-01 10:00Z', TIMESTAMPTZ '2026-12-10 14:50Z' " + Espacio + " RETURNING id, espacio_id), " +
        "ocupado AS (UPDATE espacios SET ocupado = true FROM cita WHERE espacios.id = cita.espacio_id) " +
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, " + ConsultasPrueba.ColumnasSembradas + ") " +
        "SELECT cita.id, 'Subsecuente', 'Control de presión', 'Cefalea ocasional', 140, 90, 80, 16, 36.5, 97, 70.00, 160, " +
        "'Sin datos de alarma', @estado, TIMESTAMPTZ '2026-12-10 14:55Z', " + ConsultasPrueba.ValoresSembrados + " FROM cita";

    private const string DeLaConsulta =
        "FROM consultas co JOIN citas ci ON ci.id = co.cita_id WHERE ci.espacio_id = (SELECT e.id " + Espacio + ")";

    /// <summary>El plan y la fecha de seguimiento propios de cada consulta cerrada.</summary>
    private const string Cierre =
        "UPDATE consultas SET plan_manejo = @plan, fecha_seguimiento = @seguimiento " +
        "WHERE id = (SELECT co.id " + DeLaConsulta + ") AND estado = 'Cerrada'";

    private const string Diagnostico =
        "INSERT INTO diagnosticos (consulta_id, cie10_id, tipo, certeza, registrado_en) " +
        "SELECT co.id, (SELECT id FROM cie10 WHERE codigo = @codigo), @tipo, 'Definitivo', TIMESTAMPTZ '2026-12-10 14:58Z' " + DeLaConsulta;

    private static readonly List<(string Hora, string Codigo, string Tipo)> Diagnosticos =
    [
        (Completa, "I10", "Principal"),
        (Completa, "E11.9", "Secundario"),
        (SinSeguimiento, "E11.9", "Principal"),
    ];

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (hora, estado, plan, seguimiento) in Sembradas)
        {
            await using var consulta = Comando(Sembrar, conexion, hora);
            consulta.Parameters.AddWithValue("paciente", Guid.Parse(PacientesPrueba.ClaveHoja));
            consulta.Parameters.AddWithValue("nombre", Paciente);
            consulta.Parameters.AddWithValue("estado", estado);
            await consulta.ExecuteNonQueryAsync();

            await using var cierre = Comando(Cierre, conexion, hora);
            cierre.Parameters.AddWithValue("plan", (object?)plan ?? DBNull.Value);
            cierre.Parameters.AddWithValue(
                "seguimiento",
                NpgsqlTypes.NpgsqlDbType.Date,
                seguimiento is null ? DBNull.Value : DateOnly.Parse(seguimiento, CultureInfo.InvariantCulture));
            await cierre.ExecuteNonQueryAsync();
        }

        foreach (var (hora, codigo, tipo) in Diagnosticos)
        {
            await using var diagnostico = Comando(Diagnostico, conexion, hora);
            diagnostico.Parameters.AddWithValue("codigo", codigo);
            diagnostico.Parameters.AddWithValue("tipo", tipo);
            await diagnostico.ExecuteNonQueryAsync();
        }
    }

    /// <summary>Comando sobre la cita de hoy de la médica de la hoja a esa hora.</summary>
    private static NpgsqlCommand Comando(string sql, NpgsqlConnection conexion, string hora)
    {
        var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("medico", UsuariosPrueba.MedicaDeLaHoja);
        comando.Parameters.AddWithValue("fecha", HorariosPrueba.FechaDisponibilidad);
        comando.Parameters.AddWithValue("hora", TimeOnly.Parse(hora, CultureInfo.InvariantCulture));
        return comando;
    }
}
