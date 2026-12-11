using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>Lecturas directas a la base de pruebas para revisar qué se guardó.</summary>
public static class ConsultasPrueba
{
    public static Task<long> ContarHorariosAsync(string cadena, DateOnly fecha) =>
        ContarAsync(cadena, "SELECT count(*) FROM horarios_atencion WHERE fecha = @fecha", ("fecha", fecha));

    public static Task<long> ContarCitasAsync(string cadena, DateOnly fecha) =>
        ContarAsync(
            cadena,
            "SELECT count(*) FROM citas ci JOIN espacios e ON e.id = ci.espacio_id " +
            "JOIN horarios_atencion h ON h.id = e.horario_id WHERE h.fecha = @fecha",
            ("fecha", fecha));

    public static Task<long> ContarEspaciosAsync(string cadena, DateOnly fecha) =>
        ContarAsync(
            cadena,
            "SELECT count(*) FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id WHERE h.fecha = @fecha",
            ("fecha", fecha));

    public static Task<long> ContarEspaciosAsync(string cadena, List<Guid> claves) =>
        ContarAsync(cadena, "SELECT count(*) FROM espacios WHERE clave = ANY(@claves)", ("claves", claves.ToArray()));

    /// <summary>La clave del espacio del médico en esa fecha y hora, o <see cref="Guid.Empty"/> si no existe.</summary>
    public static async Task<Guid> ClaveEspacioAsync(string cadena, string medico, DateOnly fecha, TimeOnly hora)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT e.clave FROM espacios e JOIN horarios_atencion h ON h.id = e.horario_id " +
            "JOIN medicos m ON m.id = h.medico_id JOIN usuarios u ON u.id = m.usuario_id " +
            "WHERE u.nombre = @medico AND h.fecha = @fecha AND e.hora_inicio = @hora",
            conexion);
        comando.Parameters.AddWithValue("medico", medico);
        comando.Parameters.AddWithValue("fecha", fecha);
        comando.Parameters.AddWithValue("hora", hora);
        return (Guid?)await comando.ExecuteScalarAsync() ?? Guid.Empty;
    }

    /// <summary>La clave de la cita no cancelada que ocupa el espacio.</summary>
    public static async Task<Guid> ClaveCitaAsync(string cadena, Guid claveEspacio)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT c.clave FROM citas c JOIN espacios e ON e.id = c.espacio_id " +
            "WHERE e.clave = @clave AND c.estado <> 'Cancelada'",
            conexion);
        comando.Parameters.AddWithValue("clave", claveEspacio);
        return (Guid)(await comando.ExecuteScalarAsync())!;
    }

    /// <summary>
    /// "Estado · motivo de cancelación · cancelada en UTC · libre u ocupado" de la cita y su espacio
    /// ("-" en lo que no tenga), o "sin cita", para revisar qué se guardó (CU-06).
    /// </summary>
    public static async Task<string> CancelacionAsync(string cadena, Guid claveCita)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT concat_ws(' · ', c.estado, coalesce(c.motivo_cancelacion, '-'), " +
            "coalesce(to_char(c.cancelada_en AT TIME ZONE 'UTC', 'YYYY-MM-DD\"T\"HH24:MI:SS\"Z\"'), '-'), " +
            "CASE WHEN e.ocupado THEN 'ocupado' ELSE 'libre' END) " +
            "FROM citas c JOIN espacios e ON e.id = c.espacio_id WHERE c.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveCita);
        return await comando.ExecuteScalarAsync() as string ?? "sin cita";
    }

    /// <summary>"Estado · llegada en UTC" de la cita, "Estado · sin llegada" o "sin cita", para revisar qué se guardó.</summary>
    public static async Task<string> EstadoCitaAsync(string cadena, Guid claveCita)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT estado || ' · ' || coalesce(to_char(llegada_en AT TIME ZONE 'UTC', " +
            "'YYYY-MM-DD\"T\"HH24:MI:SS\"Z\"'), 'sin llegada') FROM citas WHERE clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveCita);
        return (string?)await comando.ExecuteScalarAsync() ?? "sin cita";
    }

    /// <summary>
    /// "Estado · tipo · motivo · TA · FC · FR · temperatura · saturación · peso · talla" de la consulta
    /// de la cita, o "sin consulta", para revisar qué se guardó.
    /// </summary>
    public static async Task<string> ConsultaDeCitaAsync(string cadena, Guid claveCita)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT concat_ws(' · ', co.estado, co.tipo, co.motivo_consulta, " +
            "co.tension_arterial_sistolica || '/' || co.tension_arterial_diastolica, co.frecuencia_cardiaca, " +
            "co.frecuencia_respiratoria, co.temperatura, co.saturacion_oxigeno, co.peso_kg, co.talla_cm) " +
            "FROM consultas co JOIN citas ci ON ci.id = co.cita_id WHERE ci.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveCita);
        return (string?)await comando.ExecuteScalarAsync() ?? "sin consulta";
    }

    /// <summary>La clave de la consulta de la cita de hoy del médico a esa hora.</summary>
    public static async Task<Guid> ClaveConsultaAsync(string cadena, string medico, TimeOnly hora)
    {
        var claveCita = await ClaveCitaAsync(cadena, await ClaveEspacioAsync(cadena, medico, HorariosPrueba.FechaDisponibilidad, hora));
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT co.clave FROM consultas co JOIN citas ci ON ci.id = co.cita_id WHERE ci.clave = @clave", conexion);
        comando.Parameters.AddWithValue("clave", claveCita);
        return (Guid)(await comando.ExecuteScalarAsync())!;
    }

    /// <summary>
    /// "código · tipo · certeza · observaciones" de cada diagnóstico de la consulta, en orden de
    /// registro y separados por "; ", o "sin diagnósticos", para revisar qué se guardó.
    /// </summary>
    public static async Task<string> DiagnosticosAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT string_agg(concat_ws(' · ', x.codigo, d.tipo, d.certeza, coalesce(d.observaciones, '-')), '; ' ORDER BY d.id) " +
            "FROM diagnosticos d JOIN consultas co ON co.id = d.consulta_id JOIN cie10 x ON x.id = d.cie10_id " +
            "WHERE co.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        var diagnosticos = await comando.ExecuteScalarAsync();
        return diagnosticos is string texto ? texto : "sin diagnósticos";
    }

    /// <summary>"respuesta · evolución · ajuste" de la nota de evolución de la consulta, o "sin nota", para revisar qué se guardó.</summary>
    public static async Task<string> NotaEvolucionAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT concat_ws(' · ', n.respuesta_tratamiento, n.evolucion, n.ajuste_tratamiento) " +
            "FROM notas_evolucion n JOIN consultas co ON co.id = n.consulta_id WHERE co.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        return (string?)await comando.ExecuteScalarAsync() ?? "sin nota";
    }

    /// <summary>"tipo · descripción · resultado" de cada acción preventiva de la consulta, separadas por "; ", o "sin acciones".</summary>
    public static async Task<string> AccionesPreventivasAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT string_agg(concat_ws(' · ', a.tipo, a.descripcion, coalesce(a.resultado, '-')), '; ' ORDER BY a.id) " +
            "FROM acciones_preventivas a JOIN consultas co ON co.id = a.consulta_id WHERE co.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        return await comando.ExecuteScalarAsync() as string ?? "sin acciones";
    }

    /// <summary>"N citas · ocupado" o "N citas · libre" del espacio, para revisar qué se guardó.</summary>
    public static async Task<string> EstadoEspacioAsync(string cadena, Guid claveEspacio)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT (SELECT count(*) FROM citas c JOIN espacios x ON x.id = c.espacio_id WHERE x.clave = @clave) || ' citas · ' || " +
            "coalesce((SELECT CASE WHEN ocupado THEN 'ocupado' ELSE 'libre' END FROM espacios WHERE clave = @clave), 'sin espacio')",
            conexion);
        comando.Parameters.AddWithValue("clave", claveEspacio);
        return (string)(await comando.ExecuteScalarAsync())!;
    }

    /// <summary>
    /// "Estado · plan · fecha de seguimiento · folio de Expediente · cerrada en UTC · estado de la cita"
    /// ("-" en lo que no tenga) de una consulta cerrada, "Abierta · estado de la cita" de una abierta,
    /// o "sin consulta", para revisar qué se guardó (CU-19).
    /// </summary>
    public static async Task<string> CierreAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT CASE WHEN co.estado = 'Abierta' THEN 'Abierta · ' || ci.estado ELSE concat_ws(' · ', co.estado, co.plan_manejo, " +
            "coalesce(to_char(co.fecha_seguimiento, 'YYYY-MM-DD'), '-'), co.folio_expediente, " +
            "to_char(co.cerrada_en AT TIME ZONE 'UTC', 'YYYY-MM-DD\"T\"HH24:MI:SS\"Z\"'), ci.estado) END " +
            "FROM consultas co JOIN citas ci ON ci.id = co.cita_id WHERE co.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        return await comando.ExecuteScalarAsync() as string ?? "sin consulta";
    }

    /// <summary>
    /// "folio · folio de Farmacia · estado · emitida en UTC · partidas" de la receta de la consulta,
    /// con cada partida como "clave dosis vía c/Nh Nd xN" y separadas por "; ", o "sin receta" (CU-17).
    /// </summary>
    public static async Task<string> RecetaAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT concat_ws(' · ', r.folio, r.folio_farmacia, r.estado, " +
            "to_char(r.emitida_en AT TIME ZONE 'UTC', 'YYYY-MM-DD\"T\"HH24:MI:SS\"Z\"'), " +
            "(SELECT string_agg(format('%s %s %s c/%sh %sd x%s', p.clave_medicamento, p.dosis, p.via_administracion, " +
            "p.frecuencia_horas, p.duracion_dias, p.cantidad), '; ' ORDER BY p.id) FROM partidas_receta p WHERE p.receta_id = r.id)) " +
            "FROM recetas r JOIN consultas co ON co.id = r.consulta_id WHERE co.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        return await comando.ExecuteScalarAsync() as string ?? "sin receta";
    }

    /// <summary>
    /// "tipo · región · justificación · prioridad · folio de Imagenología · solicitud en UTC" de cada
    /// estudio de la consulta, en orden de registro y separados por "; ", o "sin estudios".
    /// </summary>
    public static async Task<string> EstudiosAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT string_agg(concat_ws(' · ', s.tipo_estudio, s.region_anatomica, s.justificacion_clinica, s.prioridad, " +
            "s.folio_imagenologia, to_char(s.solicitada_en AT TIME ZONE 'UTC', 'YYYY-MM-DD\"T\"HH24:MI:SS\"Z\"')), '; ' ORDER BY s.id) " +
            "FROM solicitudes_estudio s JOIN consultas co ON co.id = s.consulta_id WHERE co.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        return await comando.ExecuteScalarAsync() as string ?? "sin estudios";
    }

    /// <summary>
    /// Las referencias guardadas de la consulta, como "Destino · motivo · código · Prioridad · folio ·
    /// folio del destino · referida en UTC", separadas por "; ", o "sin referencias".
    /// </summary>
    public static async Task<string> ReferenciasAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT string_agg(concat_ws(' · ', r.servicio_destino, r.motivo, x.codigo, r.prioridad, r.folio, r.folio_destino, " +
            "to_char(r.referida_en AT TIME ZONE 'UTC', 'YYYY-MM-DD\"T\"HH24:MI:SS\"Z\"')), '; ' ORDER BY r.id) " +
            "FROM referencias r JOIN consultas co ON co.id = r.consulta_id JOIN diagnosticos d ON d.id = r.diagnostico_id " +
            "JOIN cie10 x ON x.id = d.cie10_id WHERE co.clave = @clave",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        return await comando.ExecuteScalarAsync() as string ?? "sin referencias";
    }

    /// <summary>El folio de Consulta Externa y el del destino de la última referencia de la consulta, o nulo si no tiene.</summary>
    public static async Task<(string Folio, string FolioDestino)?> UltimaReferenciaAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT r.folio, r.folio_destino FROM referencias r JOIN consultas co ON co.id = r.consulta_id " +
            "WHERE co.clave = @clave ORDER BY r.id DESC LIMIT 1",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        await using var lector = await comando.ExecuteReaderAsync();
        return await lector.ReadAsync() ? (lector.GetString(0), lector.GetString(1)) : null;
    }

    /// <summary>Clave del estudio con ese folio de Imagenología, o una nueva (que no existe) si no hay ninguno.</summary>
    public static async Task<Guid> ClaveEstudioAsync(string cadena, string folio)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand("SELECT clave FROM solicitudes_estudio WHERE folio_imagenologia = @folio", conexion);
        comando.Parameters.AddWithValue("folio", folio);
        return await comando.ExecuteScalarAsync() as Guid? ?? Guid.NewGuid();
    }

    /// <summary>Folio de Imagenología del último estudio solicitado en la consulta, o nulo si no tiene.</summary>
    public static async Task<string?> UltimoFolioEstudioAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT s.folio_imagenologia FROM solicitudes_estudio s JOIN consultas co ON co.id = s.consulta_id " +
            "WHERE co.clave = @clave ORDER BY s.id DESC LIMIT 1",
            conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        return await comando.ExecuteScalarAsync() as string;
    }

    /// <summary>Folio de la nota de la consulta, o nulo si no existe.</summary>
    public static async Task<string?> FolioNotaAsync(string cadena, Guid claveConsulta)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand("SELECT folio_nota FROM consultas WHERE clave = @clave", conexion);
        comando.Parameters.AddWithValue("clave", claveConsulta);
        return await comando.ExecuteScalarAsync() as string;
    }

    /// <summary>Clave pública de la especialidad con ese nombre.</summary>
    public static async Task<Guid> ClaveEspecialidadAsync(string cadena, string nombre)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand("SELECT clave FROM especialidades WHERE nombre = @nombre", conexion);
        comando.Parameters.AddWithValue("nombre", nombre);
        return (Guid)(await comando.ExecuteScalarAsync())!;
    }

    /// <summary>Clave pública del médico con ese nombre.</summary>
    public static async Task<Guid> ClaveMedicoAsync(string cadena, string nombre)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT m.clave FROM medicos m JOIN usuarios u ON u.id = m.usuario_id WHERE u.nombre = @nombre", conexion);
        comando.Parameters.AddWithValue("nombre", nombre);
        return (Guid)(await comando.ExecuteScalarAsync())!;
    }

    /// <summary>Columnas del folio y del cierre (scripts 015 y 016) en las consultas sembradas.</summary>
    public const string ColumnasSembradas = "folio_nota, plan_manejo, folio_expediente, cerrada_en";

    /// <summary>
    /// Valores de <see cref="ColumnasSembradas"/> para una consulta sembrada con estado <c>@estado</c>:
    /// su folio de la secuencia y, si está cerrada, un cierre de 15 minutos después de su inicio.
    /// </summary>
    public const string ValoresSembrados =
        "'CE-NOTA-2026-' || lpad(nextval('consultas_folio_nota')::text, 6, '0'), " +
        "CASE WHEN @estado = 'Cerrada' THEN 'Plan sembrado' END, " +
        "CASE WHEN @estado = 'Cerrada' THEN 'EXP-SEMBRADO' END, " +
        "CASE WHEN @estado = 'Cerrada' THEN TIMESTAMPTZ '2026-12-10 15:10Z' END";

    private static async Task<long> ContarAsync(string cadena, string sql, (string Nombre, object Valor) parametro)
    {
        await using var conexion = new NpgsqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
        return (long)(await comando.ExecuteScalarAsync())!;
    }
}
