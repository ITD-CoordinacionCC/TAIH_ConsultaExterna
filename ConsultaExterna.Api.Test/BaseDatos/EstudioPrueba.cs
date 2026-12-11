using System.Globalization;
using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Consultas de las solicitudes de estudio (CU-14). Hoy el médico del estudio atiende de 12:00 a 15:00
/// en el Consultorio 1; cada cita tiene su consulta abierta, iniciada a las 14:55 UTC, y cada prueba usa
/// la suya. La de las 14:00 está cerrada y la de las 14:30 ya tiene un estudio sembrado, con un folio
/// fijo. Además siembra dos estudios en la consulta completa del cierre (CU-19) y dos en la completa de
/// la hoja (CU-20).
/// </summary>
public static class EstudioPrueba
{
    public const string Completa = "12:00";
    public const string Validacion = "12:30";
    public const string Rechazada = "13:00";
    public const string Fallas = "13:30";
    public const string Cerrada = "14:00";
    public const string ConEstudio = "14:30";

    public const string FolioSembrado = "IMG-SOL-SEMBRADA";
    public const string FolioRadiografia = "IMG-SOL-SEMBRADA-RX";

    /// <summary>El estudio sembrado, como lo resume <c>ConsultasPrueba.EstudiosAsync</c>.</summary>
    public const string EstudioSembrado =
        "Ultrasonido · Abdomen superior · Dolor en hipocondrio derecho · Ordinaria · " + FolioSembrado + " · 2026-12-10T14:57:00Z";

    private const string Abierta = "Abierta";

    private static readonly List<(string Hora, string Estado)> Sembradas =
    [
        (Completa, Abierta), (Validacion, Abierta), (Rechazada, Abierta), (Fallas, Abierta), (Cerrada, "Cerrada"), (ConEstudio, Abierta),
    ];

    private const string Espacio =
        "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
        "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
        "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora";

    private const string Sembrar =
        "WITH cita AS (" +
        "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en) " +
        "SELECT e.id, @paciente, 'Paciente del estudio', 'Tos persistente', " +
        "CASE WHEN @estado = 'Cerrada' THEN 'Atendida' ELSE 'EnConsulta' END, " +
        "TIMESTAMPTZ '2026-12-01 10:00Z', TIMESTAMPTZ '2026-12-10 14:50Z' " + Espacio + " RETURNING id, espacio_id), " +
        "ocupado AS (UPDATE espacios SET ocupado = true FROM cita WHERE espacios.id = cita.espacio_id) " +
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, " + ConsultasPrueba.ColumnasSembradas + ") " +
        "SELECT cita.id, 'PrimeraVez', 'Tos persistente', 'Tos seca de tres semanas', 118, 76, 80, 18, 36.8, 96, 70.00, 172, " +
        "'Estertores en base derecha', @estado, TIMESTAMPTZ '2026-12-10 14:55Z', " + ConsultasPrueba.ValoresSembrados + " FROM cita";

    /// <summary>El ultrasonido sembrado y, si <c>@dos</c>, después una radiografía de tórax preferente.</summary>
    private const string Estudios =
        "INSERT INTO solicitudes_estudio (consulta_id, tipo_estudio, region_anatomica, justificacion_clinica, prioridad, " +
        "folio_imagenologia, solicitada_en) " +
        "SELECT co.id, s.tipo, s.region, s.justificacion, s.prioridad, s.folio, TIMESTAMPTZ '2026-12-10 14:57Z' " +
        "FROM consultas co JOIN citas ci ON ci.id = co.cita_id, " +
        "(VALUES (1, 'Ultrasonido', 'Abdomen superior', 'Dolor en hipocondrio derecho', 'Ordinaria', '" + FolioSembrado + "'), " +
        "(2, 'Radiografia', 'Tórax', 'Tos persistente', 'Preferente', '" + FolioRadiografia + "')) " +
        "AS s (orden, tipo, region, justificacion, prioridad, folio) " +
        "WHERE ci.espacio_id = (SELECT e.id " + Espacio + ") AND (s.orden = 1 OR @dos) ORDER BY s.orden";

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (hora, estado) in Sembradas)
        {
            await using var consulta = Comando(Sembrar, conexion, (UsuariosPrueba.MedicoDelEstudio, HorariosPrueba.FechaDisponibilidad, hora));
            consulta.Parameters.AddWithValue("paciente", Guid.Parse(PacientesPrueba.ClaveEstudio));
            consulta.Parameters.AddWithValue("estado", estado);
            await consulta.ExecuteNonQueryAsync();
        }

        await SembrarEstudiosAsync(conexion, (UsuariosPrueba.MedicoDelEstudio, HorariosPrueba.FechaDisponibilidad, ConEstudio), false);
        await SembrarEstudiosAsync(conexion, (UsuariosPrueba.MedicoDelCierre, HorariosPrueba.FechaDisponibilidad, CierrePrueba.Completa), true);
        await SembrarEstudiosAsync(conexion, (UsuariosPrueba.MedicaDeLaHoja, HorariosPrueba.FechaDisponibilidad, HojaPrueba.Completa), true);
    }

    /// <summary>Siembra el ultrasonido y, si se piden dos, la radiografía, en la consulta de la cita del médico a esa fecha y hora.</summary>
    private static async Task SembrarEstudiosAsync(NpgsqlConnection conexion, (string Medico, DateOnly Fecha, string Hora) cita, bool dos)
    {
        await using var estudios = Comando(Estudios, conexion, cita);
        estudios.Parameters.AddWithValue("dos", dos);
        await estudios.ExecuteNonQueryAsync();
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
