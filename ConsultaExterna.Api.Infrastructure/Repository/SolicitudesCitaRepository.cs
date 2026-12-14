using System.Data;
using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;
using C = ConsultaExterna.Api.Domain.Entidades.Cita.Columnas;
using E = ConsultaExterna.Api.Domain.Entidades.Espacio.Columnas;
using H = ConsultaExterna.Api.Domain.Entidades.HorarioAtencion.Columnas;
using S = ConsultaExterna.Api.Domain.Entidades.SolicitudCita.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

/// <summary>
/// Solicitudes de cita de otros módulos (REC-003). El estado no se guarda: una solicitud está
/// pendiente si no tiene cita o si su cita se canceló.
/// </summary>
public sealed class SolicitudesCitaRepository : Repository<SolicitudCita>, ISolicitudesCitaRepository
{
    /// <summary>Secuencia del número del folio de las solicitudes de cita (script 020).</summary>
    private const string SecuenciaFolio = "solicitudes_cita_folio";

    private static readonly Columna IdCita = new("id_cita", DbType.Int64);
    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;
    private static readonly string NombreEspecialidad = Especialidad.Columnas.Nombre.Nombre;

    private static readonly string SiguienteNumero = $"SELECT nextval('{SecuenciaFolio}')";

    private static readonly string EspecialidadPorNombre =
        $"SELECT {Id} FROM {Especialidad.Tabla} WHERE {NombreEspecialidad} = @{NombreEspecialidad}";

    private static readonly string Existencia =
        $"SELECT EXISTS (SELECT 1 FROM {SolicitudCita.Tabla} WHERE {S.ModuloOrigen.Nombre} = @{S.ModuloOrigen.Nombre} " +
        $"AND {S.FolioReferencia.Nombre} = @{S.FolioReferencia.Nombre})";

    /// <summary>La cita solo cuenta si no se canceló; si se canceló, la fecha queda nula.</summary>
    private static readonly string ConsultaPorFolio =
        $"SELECT sc.{S.Folio.Nombre}, h.{H.Fecha.Nombre} + e.{E.HoraInicio.Nombre} AS {nameof(SolicitudCitaLeida.FechaCita)} " +
        $"FROM {SolicitudCita.Tabla} sc " +
        $"LEFT JOIN {Cita.Tabla} ci ON ci.{Id} = sc.{S.CitaId.Nombre} AND ci.{C.Estado.Nombre} <> @{C.Estado.Nombre} " +
        $"LEFT JOIN {Espacio.Tabla} e ON e.{Id} = ci.{C.EspacioId.Nombre} " +
        $"LEFT JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"WHERE sc.{S.Folio.Nombre} = @{S.Folio.Nombre}";

    private static readonly string ConsultaPendientes =
        $"SELECT sc.{Clave}, sc.{S.Folio.Nombre}, sc.{S.ModuloOrigen.Nombre}, sc.{S.FolioReferencia.Nombre}, " +
        $"sc.{S.ClavePaciente.Nombre}, s.{Clave} AS {nameof(SolicitudPendiente.ClaveEspecialidad)}, " +
        $"s.{NombreEspecialidad} AS {nameof(SolicitudPendiente.Especialidad)}, sc.{S.FechaSugerida.Nombre}, sc.{S.Motivo.Nombre} " +
        $"FROM {SolicitudCita.Tabla} sc JOIN {Especialidad.Tabla} s ON s.{Id} = sc.{S.EspecialidadId.Nombre} " +
        $"LEFT JOIN {Cita.Tabla} ci ON ci.{Id} = sc.{S.CitaId.Nombre} " +
        $"WHERE ci.{Id} IS NULL OR ci.{C.Estado.Nombre} = @{C.Estado.Nombre} " +
        $"ORDER BY sc.{S.FechaSugerida.Nombre}, sc.{Id}";

    private static readonly string ConsultaParaCita =
        $"SELECT sc.{S.ClavePaciente.Nombre}, s.{NombreEspecialidad} AS {nameof(SolicitudParaCita.Especialidad)}, " +
        $"COALESCE(ci.{C.Estado.Nombre} <> @{C.Estado.Nombre}, false) AS {nameof(SolicitudParaCita.Programada)} " +
        $"FROM {SolicitudCita.Tabla} sc JOIN {Especialidad.Tabla} s ON s.{Id} = sc.{S.EspecialidadId.Nombre} " +
        $"LEFT JOIN {Cita.Tabla} ci ON ci.{Id} = sc.{S.CitaId.Nombre} " +
        $"WHERE sc.{Clave} = @{Clave} FOR UPDATE OF sc";

    private static readonly string ActualizacionCita =
        $"UPDATE {SolicitudCita.Tabla} SET {S.CitaId.Nombre} = @{IdCita.Nombre} WHERE {Clave} = @{Clave}";

    public async Task<long?> LeerEspecialidadAsync(DbTransaction transaccion, string nombre, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            EspecialidadPorNombre, Parametros((Especialidad.Columnas.Nombre, nombre)), transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<long?>(comando);
    }

    public async Task<bool> ExisteAsync(
        DbTransaction transaccion,
        string moduloOrigen,
        string folioReferencia,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            Existencia,
            Parametros((S.ModuloOrigen, moduloOrigen), (S.FolioReferencia, folioReferencia)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.ExecuteScalarAsync<bool>(comando);
    }

    public async Task<long> SiguienteNumeroAsync(DbTransaction transaccion, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(SiguienteNumero, transaction: transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.ExecuteScalarAsync<long>(comando);
    }

    public async Task<SolicitudCitaLeida?> LeerPorFolioAsync(DbConnection conexion, string folio, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaPorFolio,
            Parametros((S.Folio, folio), (C.Estado, nameof(EstadoCita.Cancelada))),
            cancellationToken: cancellationToken);
        return await conexion.QuerySingleOrDefaultAsync<SolicitudCitaLeida>(comando);
    }

    public async Task<List<SolicitudPendiente>> ListarPendientesAsync(DbConnection conexion, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaPendientes, Parametros((C.Estado, nameof(EstadoCita.Cancelada))), cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<SolicitudPendiente>(comando)).AsList();
    }

    public async Task<SolicitudParaCita?> BloquearParaCitaAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaParaCita,
            Parametros((ColumnasComunes.Clave, clave), (C.Estado, nameof(EstadoCita.Cancelada))),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<SolicitudParaCita>(comando);
    }

    public async Task LigarCitaAsync(DbTransaction transaccion, Guid clave, long citaId, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ActualizacionCita,
            Parametros((IdCita, citaId), (ColumnasComunes.Clave, clave)),
            transaccion,
            cancellationToken: cancellationToken);
        await transaccion.Connection!.ExecuteAsync(comando);
    }
}
