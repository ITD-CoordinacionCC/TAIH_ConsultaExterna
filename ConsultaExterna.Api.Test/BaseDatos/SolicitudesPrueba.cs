using System.Globalization;
using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Solicitudes de cita de Piso Hospitalario (REC-003) sembradas, todas para el 2026-12-23. Cada prueba
/// usa las suyas, para que el orden de ejecución no importe. Sus folios empiezan en 900001, para no
/// chocar con los que da la secuencia.
/// </summary>
public static class SolicitudesPrueba
{
    public const string ModuloOrigen = "HOS";
    public const string Motivo = "Seguimiento después del alta";
    public const string Inexistente = "inexistente";

    /// <summary>Pendientes que el CU-04 agenda en la API, en la Web y en la prueba del rollback.</summary>
    public const string PorAgendar = "HOS-AGENDAR";
    public const string PorAgendarWeb = "HOS-WEB";
    public const string PorAgendarRollback = "HOS-ROLLBACK";

    /// <summary>Ya tiene su cita agendada a las 08:00.</summary>
    public const string Programada = "HOS-PROGRAMADA";

    /// <summary>Su cita de las 08:30 se canceló: vuelve a estar pendiente.</summary>
    public const string ConCitaCancelada = "HOS-CANCELADA";

    /// <summary>Pendiente de otro paciente, el que no tiene vigencia.</summary>
    public const string DeOtroPaciente = "HOS-OTRO-PACIENTE";

    /// <summary>Pendiente de Pediatría; el médico de las solicitudes es de Medicina Interna.</summary>
    public const string DePediatria = "HOS-PEDIATRIA";

    public const string FolioProgramada = "CE-SC-2026-900004";
    public const string FolioConCitaCancelada = "CE-SC-2026-900005";

    /// <summary>Folio de referencia, paciente, especialidad y hora de la cita que la atiende (nula si no tiene).</summary>
    private static readonly List<(string Referencia, string Paciente, string Especialidad, TimeOnly? Cita)> Sembradas =
    [
        (PorAgendar, PacientesPrueba.ClaveVigente, MedicinaInterna, null),
        (PorAgendarWeb, PacientesPrueba.ClaveVigente, MedicinaInterna, null),
        (PorAgendarRollback, PacientesPrueba.ClaveVigente, MedicinaInterna, null),
        (Programada, PacientesPrueba.ClaveVigente, MedicinaInterna, new(8, 0)),
        (ConCitaCancelada, PacientesPrueba.ClaveVigente, MedicinaInterna, new(8, 30)),
        (DeOtroPaciente, PacientesPrueba.ClaveSinVigencia, MedicinaInterna, null),
        (DePediatria, PacientesPrueba.ClaveVigente, "Pediatría", null),
    ];

    private const string MedicinaInterna = "Medicina Interna";

    private const string CitaDelMedico =
        "(SELECT ci.id FROM citas ci JOIN espacios e ON e.id = ci.espacio_id " +
        "JOIN horarios_atencion h ON h.id = e.horario_id JOIN medicos m ON m.id = h.medico_id " +
        "JOIN usuarios u ON u.id = m.usuario_id WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora)";

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        for (var i = 0; i < Sembradas.Count; i++)
        {
            var (referencia, paciente, especialidad, cita) = Sembradas[i];
            await using var comando = new NpgsqlCommand(
                "INSERT INTO solicitudes_cita (folio, modulo_origen, folio_referencia, clave_paciente, especialidad_id, " +
                "fecha_sugerida, motivo, cita_id, recibida_en) " +
                "SELECT @folio, @modulo, @referencia, @paciente, s.id, @fecha, @motivo, " + CitaDelMedico + ", " +
                "TIMESTAMPTZ '2026-12-09 18:00Z' FROM especialidades s WHERE s.nombre = @especialidad",
                conexion);
            comando.Parameters.AddWithValue("folio", string.Create(CultureInfo.InvariantCulture, $"CE-SC-2026-{900001 + i}"));
            comando.Parameters.AddWithValue("modulo", ModuloOrigen);
            comando.Parameters.AddWithValue("referencia", referencia);
            comando.Parameters.AddWithValue("paciente", Guid.Parse(paciente));
            comando.Parameters.AddWithValue("fecha", HorariosPrueba.FechaSolicitudes);
            comando.Parameters.AddWithValue("motivo", Motivo);
            comando.Parameters.AddWithValue("especialidad", especialidad);
            comando.Parameters.AddWithValue("medico", UsuariosPrueba.MedicoDeLasSolicitudes);
            comando.Parameters.AddWithValue("hora", NpgsqlTypes.NpgsqlDbType.Time, (object?)cita ?? DBNull.Value);
            await comando.ExecuteNonQueryAsync();
        }
    }

    /// <summary>Clave de la solicitud con ese folio de referencia; <c>inexistente</c> da una que no existe.</summary>
    public static async Task<Guid> ClaveAsync(string cadena, string referencia)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand("SELECT clave FROM solicitudes_cita WHERE folio_referencia = @referencia", conexion);
        comando.Parameters.AddWithValue("referencia", referencia);
        return (Guid?)await comando.ExecuteScalarAsync() ?? Guid.Parse("019b0a3c-0000-7000-8000-0000000000ff");
    }

    /// <summary>
    /// Cómo quedó guardada la solicitud de ese módulo y folio de referencia: "folio · paciente ·
    /// especialidad · fecha sugerida · motivo · hora de su cita no cancelada" ("pendiente" si no tiene),
    /// o "sin solicitud".
    /// </summary>
    public static async Task<string> GuardadaAsync(string cadena, string modulo, string referencia)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT coalesce((SELECT sc.folio || ' · ' || sc.clave_paciente || ' · ' || s.nombre || ' · ' || sc.fecha_sugerida || ' · ' || " +
            "sc.motivo || ' · ' || coalesce(to_char(e.hora_inicio, 'HH24:MI'), 'pendiente') " +
            "FROM solicitudes_cita sc JOIN especialidades s ON s.id = sc.especialidad_id " +
            "LEFT JOIN citas ci ON ci.id = sc.cita_id AND ci.estado <> 'Cancelada' LEFT JOIN espacios e ON e.id = ci.espacio_id " +
            "WHERE sc.modulo_origen = @modulo AND sc.folio_referencia = @referencia), 'sin solicitud')",
            conexion);
        comando.Parameters.AddWithValue("modulo", modulo);
        comando.Parameters.AddWithValue("referencia", referencia);
        return (string)(await comando.ExecuteScalarAsync())!;
    }
}
