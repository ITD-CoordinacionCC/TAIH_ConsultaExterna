using System.Globalization;
using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Consultas de las referencias a otros servicios (CU-18). Hoy el médico de la referencia atiende de
/// 12:00 a 16:30 en el Consultorio 2; cada cita tiene su consulta, iniciada a las 14:55 UTC, con E11.9
/// principal e I10 secundario, y cada prueba usa la suya. Las de las 12:00 a las 13:30 reciben una
/// referencia a cada destino, la de las 16:00 una a Urgencias que no es urgente, y la de las 15:30 está
/// cerrada. Además siembra una referencia a Quirófano
/// en la consulta completa del cierre (CU-19) y en la completa de la hoja (CU-20).
/// </summary>
public static class ReferenciaPrueba
{
    public const string Quirofano = "12:00";
    public const string PisoHospitalario = "12:30";
    public const string Urgencias = "13:00";
    public const string TrabajoSocial = "13:30";
    public const string Validacion = "14:00";
    public const string Rechazada = "14:30";
    public const string Fallas = "15:00";
    public const string Cerrada = "15:30";
    public const string UrgenciasNormal = "16:00";

    public const string FolioSembrado = "CE-REF-2026-900001";
    public const string FolioDestinoSembrado = "QX-SOL-SEMBRADA";
    public const string MotivoSembrado = "Colecistitis crónica litiásica";

    private const string Abierta = "Abierta";

    private static readonly List<(string Hora, string Estado)> Sembradas =
    [
        (Quirofano, Abierta), (PisoHospitalario, Abierta), (Urgencias, Abierta), (TrabajoSocial, Abierta),
        (Validacion, Abierta), (Rechazada, Abierta), (Fallas, Abierta), (Cerrada, "Cerrada"), (UrgenciasNormal, Abierta),
    ];

    private const string Espacio =
        "FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
        "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
        "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora";

    private const string Sembrar =
        "WITH cita AS (" +
        "INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en) " +
        "SELECT e.id, @paciente, 'Paciente de la referencia', 'Dolor abdominal', " +
        "CASE WHEN @estado = 'Cerrada' THEN 'Atendida' ELSE 'EnConsulta' END, " +
        "TIMESTAMPTZ '2026-12-01 10:00Z', TIMESTAMPTZ '2026-12-10 14:50Z' " + Espacio + " RETURNING id, espacio_id), " +
        "ocupado AS (UPDATE espacios SET ocupado = true FROM cita WHERE espacios.id = cita.espacio_id) " +
        "INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica, " +
        "tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura, saturacion_oxigeno, " +
        "peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, " + ConsultasPrueba.ColumnasSembradas + ") " +
        "SELECT cita.id, 'PrimeraVez', 'Dolor abdominal', 'Dolor en hipocondrio derecho de un mes', 130, 85, 82, 18, 36.6, 97, 88.00, 168, " +
        "'Murphy positivo', @estado, TIMESTAMPTZ '2026-12-10 14:55Z', " + ConsultasPrueba.ValoresSembrados + " FROM cita";

    private const string Diagnosticos =
        "INSERT INTO diagnosticos (consulta_id, cie10_id, tipo, certeza, registrado_en) " +
        "SELECT co.id, x.id, d.tipo, 'Definitivo', TIMESTAMPTZ '2026-12-10 14:58Z' " +
        "FROM (VALUES ('E11.9', 'Principal'), ('I10', 'Secundario')) AS d (codigo, tipo) JOIN cie10 x ON x.codigo = d.codigo, " +
        "consultas co JOIN citas ci ON ci.id = co.cita_id WHERE ci.espacio_id = (SELECT e.id " + Espacio + ")";

    /// <summary>Una referencia preferente a Quirófano justificada por el E11.9 de la consulta.</summary>
    private const string Referencia =
        "INSERT INTO referencias (consulta_id, diagnostico_id, servicio_destino, motivo, prioridad, folio, folio_destino, referida_en) " +
        "SELECT co.id, d.id, 'Quirofano', '" + MotivoSembrado + "', 'Preferente', @folio, '" + FolioDestinoSembrado + "', " +
        "TIMESTAMPTZ '2026-12-10 14:59Z' FROM consultas co JOIN citas ci ON ci.id = co.cita_id " +
        "JOIN diagnosticos d ON d.consulta_id = co.id JOIN cie10 x ON x.id = d.cie10_id AND x.codigo = 'E11.9' " +
        "WHERE ci.espacio_id = (SELECT e.id " + Espacio + ")";

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (hora, estado) in Sembradas)
        {
            var cita = (UsuariosPrueba.MedicoDeLaReferencia, HorariosPrueba.FechaDisponibilidad, hora);
            await using var consulta = Comando(Sembrar, conexion, cita);
            consulta.Parameters.AddWithValue("paciente", Guid.Parse(PacientesPrueba.ClaveReferencia));
            consulta.Parameters.AddWithValue("estado", estado);
            await consulta.ExecuteNonQueryAsync();
            await using var diagnosticos = Comando(Diagnosticos, conexion, cita);
            await diagnosticos.ExecuteNonQueryAsync();
        }

        await SembrarReferenciaAsync(conexion, (UsuariosPrueba.MedicoDelCierre, HorariosPrueba.FechaDisponibilidad, CierrePrueba.Completa), FolioSembrado);
        await SembrarReferenciaAsync(conexion, (UsuariosPrueba.MedicaDeLaHoja, HorariosPrueba.FechaDisponibilidad, HojaPrueba.Completa), "CE-REF-2026-900002");
    }

    private static async Task SembrarReferenciaAsync(NpgsqlConnection conexion, (string Medico, DateOnly Fecha, string Hora) cita, string folio)
    {
        await using var referencia = Comando(Referencia, conexion, cita);
        referencia.Parameters.AddWithValue("folio", folio);
        await referencia.ExecuteNonQueryAsync();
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
