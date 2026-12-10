using System.Globalization;
using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Consultas de las recetas (CU-17). Hoy el médico de la receta atiende de 10:00 a 15:00 en el
/// Consultorio 10; cada cita tiene su consulta abierta, iniciada a las 14:55 UTC, y cada prueba usa la
/// suya. La de las 11:00 ya tiene receta y la de las 13:30 está cerrada. Además siembra una receta
/// en la consulta completa del cierre (CU-19), en la completa de la hoja (CU-20) y en la consulta de
/// las 08:00 del historial (CU-13), con un folio fijo para cada una.
/// </summary>
public static class RecetaPrueba
{
    public const string Completa = "10:00";
    public const string ConVale = "10:30";
    public const string ConReceta = "11:00";
    public const string Validacion = "11:30";
    public const string Rechazada = "12:00";
    public const string ClaveNoExiste = "12:30";
    public const string Fallas = "13:00";
    public const string Cerrada = "13:30";
    public const string Rollback = "14:00";

    public const string FolioConReceta = "CE-REC-2026-900001";
    public const string FolioCierre = "CE-REC-2026-900002";
    public const string FolioHoja = "CE-REC-2026-900003";
    public const string FolioHistorial = "CE-REC-2026-900004";
    public const string FolioFarmaciaSembrado = "FAR-REC-SEMBRADA";

    /// <summary>
    /// Las partidas de cada receta sembrada: metformina de 850 mg oral cada 12 horas por 30 días, dos
    /// cajas; y salbutamol inhalado cada hora por un día, un inhalador.
    /// </summary>
    public const string PartidasSembradas = "010.000.1042.00 850 mg Oral c/12h 30d x2; 010.000.0429.00 100 mcg Inhalada c/1h 1d x1";

    private const string Abierta = "Abierta";

    private static readonly List<(string Hora, string Estado)> Sembradas =
    [
        (Completa, Abierta), (ConVale, Abierta), (ConReceta, Abierta), (Validacion, Abierta), (Rechazada, Abierta),
        (ClaveNoExiste, Abierta), (Fallas, Abierta), (Cerrada, "Cerrada"), (Rollback, Abierta),
    ];

    private const string Espacio =
        "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
        "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
        "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora";

    private const string Sembrar =
        "WITH cita AS (" +
        "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en) " +
        "SELECT e.id, @paciente, 'Paciente de la receta', 'Control', " +
        "CASE WHEN @estado = 'Cerrada' THEN 'Atendida' ELSE 'EnConsulta' END, " +
        "TIMESTAMPTZ '2026-12-01 10:00Z', TIMESTAMPTZ '2026-12-10 14:50Z' " + Espacio + " RETURNING id, espacio_id), " +
        "ocupado AS (UPDATE espacios SET ocupado = true FROM cita WHERE espacios.id = cita.espacio_id) " +
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, " + ConsultasPrueba.ColumnasSembradas + ") " +
        "SELECT cita.id, 'Subsecuente', 'Control de glucosa', 'Sed y cansancio', 125, 80, 76, 16, 36.5, 97, 80.00, 168, " +
        "'Sin datos de alarma', @estado, TIMESTAMPTZ '2026-12-10 14:55Z', " + ConsultasPrueba.ValoresSembrados + " FROM cita";

    private const string Receta =
        "WITH receta AS (" +
        "INSERT INTO recetas (consulta_id, folio, folio_farmacia, estado, emitida_en) " +
        "SELECT co.id, @folio, '" + FolioFarmaciaSembrado + "', 'ListaParaRecoger', TIMESTAMPTZ '2026-12-10 14:57Z' " +
        "FROM consultas co JOIN citas ci ON ci.id = co.cita_id WHERE ci.espacio_id = (SELECT e.id " + Espacio + ") RETURNING id) " +
        "INSERT INTO partidas_receta (receta_id, clave_medicamento, dosis, via_administracion, frecuencia_horas, duracion_dias, cantidad) " +
        "SELECT receta.id, p.clave, p.dosis, p.via, p.frecuencia, p.duracion, p.cantidad FROM receta, " +
        "(VALUES (1, '010.000.1042.00', '850 mg', 'Oral', 12, 30, 2), (2, '010.000.0429.00', '100 mcg', 'Inhalada', 1, 1, 1)) " +
        "AS p (orden, clave, dosis, via, frecuencia, duracion, cantidad) ORDER BY p.orden";

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (hora, estado) in Sembradas)
        {
            await using var consulta = Comando(Sembrar, conexion, (UsuariosPrueba.MedicoDeLaReceta, HorariosPrueba.FechaDisponibilidad, hora));
            consulta.Parameters.AddWithValue("paciente", Guid.Parse(PacientesPrueba.ClaveReceta));
            consulta.Parameters.AddWithValue("estado", estado);
            await consulta.ExecuteNonQueryAsync();
        }

        await SembrarRecetaAsync(conexion, (UsuariosPrueba.MedicoDeLaReceta, HorariosPrueba.FechaDisponibilidad, ConReceta), FolioConReceta);
        await SembrarRecetaAsync(conexion, (UsuariosPrueba.MedicoDelCierre, HorariosPrueba.FechaDisponibilidad, CierrePrueba.Completa), FolioCierre);
        await SembrarRecetaAsync(conexion, (UsuariosPrueba.MedicaDeLaHoja, HorariosPrueba.FechaDisponibilidad, HojaPrueba.Completa), FolioHoja);
        await SembrarRecetaAsync(conexion, (UsuariosPrueba.MedicoDelHistorial, HorariosPrueba.FechaHistorial, "08:00"), FolioHistorial);
    }

    /// <summary>Siembra una receta con <see cref="PartidasSembradas"/> en la consulta de la cita del médico a esa fecha y hora.</summary>
    private static async Task SembrarRecetaAsync(NpgsqlConnection conexion, (string Medico, DateOnly Fecha, string Hora) cita, string folio)
    {
        await using var receta = Comando(Receta, conexion, cita);
        receta.Parameters.AddWithValue("folio", folio);
        await receta.ExecuteNonQueryAsync();
    }

    private static NpgsqlCommand Comando(string sql, NpgsqlConnection conexion, (string Medico, DateOnly Fecha, string Hora) cita)
    {
        var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("medico", cita.Medico);
        comando.Parameters.AddWithValue("fecha", cita.Fecha);
        comando.Parameters.AddWithValue("hora", TimeOnly.Parse(cita.Hora, CultureInfo.InvariantCulture));
        return comando;
    }
}
