using System.Data;
using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;
using E = ConsultaExterna.Api.Domain.Entidades.Espacio.Columnas;
using H = ConsultaExterna.Api.Domain.Entidades.HorarioAtencion.Columnas;
using M = ConsultaExterna.Api.Domain.Entidades.Medico.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class EspaciosRepository : Repository<Espacio>, IEspaciosRepository
{
    private static readonly Columna ClaveEspecialidad = new("clave_especialidad", DbType.Guid);
    private static readonly Columna ClaveMedico = new("clave_medico", DbType.Guid);
    // DateTime2 es timestamp sin zona: la hora local del hospital, comparable con fecha + hora del espacio.
    private static readonly Columna Ahora = new("ahora", DbType.DateTime2);
    private static readonly Columna ClaveEspacio = new("clave_espacio", DbType.Guid);
    private static readonly Columna IdEspacio = new("id_espacio", DbType.Int64);

    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    /// <summary>Un médico opcional se filtra con <c>@clave_medico IS NULL</c>, sin armar SQL distinto.</summary>
    private static readonly string ConsultaLibres =
        $"SELECT e.{Clave}, e.{E.HoraInicio.Nombre}, e.{E.HoraFin.Nombre}, " +
        $"m.{Clave} AS {nameof(EspacioDisponible.ClaveMedico)}, " +
        $"u.{Usuario.Columnas.Nombre.Nombre} AS {nameof(EspacioDisponible.NombreMedico)}, " +
        $"s.{Especialidad.Columnas.Nombre.Nombre} AS {nameof(EspacioDisponible.Especialidad)}, " +
        $"c.{Clave} AS {nameof(EspacioDisponible.ClaveConsultorio)}, " +
        $"c.{Consultorio.Columnas.Nombre.Nombre} AS {nameof(EspacioDisponible.NombreConsultorio)} " +
        $"FROM {UnionesEspacio.Tablas} " +
        $"WHERE s.{Clave} = @{ClaveEspecialidad.Nombre} AND h.{H.Fecha.Nombre} = @{H.Fecha.Nombre} " +
        $"AND (@{ClaveMedico.Nombre} IS NULL OR m.{Clave} = @{ClaveMedico.Nombre}) " +
        $"AND NOT e.{E.Ocupado.Nombre} " +
        $"AND h.{H.Fecha.Nombre} + e.{E.HoraInicio.Nombre} > @{Ahora.Nombre} " +
        $"ORDER BY e.{E.HoraInicio.Nombre}, u.{Usuario.Columnas.Nombre.Nombre}";

    /// <summary>Los bloqueos solo toman la fila del espacio (<c>FOR UPDATE OF e</c>), no la de su médico ni su consultorio.</summary>
    private static readonly string SeleccionDetalle =
        $"SELECT e.{Id}, e.{Clave}, e.{E.Ocupado.Nombre}, {UnionesEspacio.Datos} FROM {UnionesEspacio.Tablas} ";

    private static readonly string ConsultaDetalle =
        $"{SeleccionDetalle}WHERE e.{Clave} = @{ClaveEspacio.Nombre} FOR UPDATE OF e";

    private static readonly string ConsultaDetallePorId =
        $"{SeleccionDetalle}WHERE e.{Id} = @{IdEspacio.Nombre} FOR UPDATE OF e";

    /// <summary>Con <c>ORDER BY</c>, PostgreSQL bloquea las filas en ese orden.</summary>
    private static readonly string ConsultaDetalles =
        $"{SeleccionDetalle}WHERE e.{Id} = @{IdEspacio.Nombre} OR e.{Clave} = @{ClaveEspacio.Nombre} " +
        $"ORDER BY e.{Id} FOR UPDATE OF e";

    private static readonly string ActualizacionOcupado =
        $"UPDATE {Espacio.Tabla} SET {E.Ocupado.Nombre} = @{E.Ocupado.Nombre} WHERE {Id} = @{IdEspacio.Nombre}";

    public async Task<List<EspacioDisponible>> ListarLibresAsync(
        DbConnection conexion,
        FiltroDisponibilidad filtro,
        CancellationToken cancellationToken)
    {
        var parametros = Parametros(
            (ClaveEspecialidad, filtro.ClaveEspecialidad),
            (H.Fecha, filtro.Fecha),
            (ClaveMedico, filtro.ClaveMedico),
            (Ahora, filtro.Ahora));
        var comando = new CommandDefinition(ConsultaLibres, parametros, cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<EspacioDisponible>(comando)).AsList();
    }

    public async Task<EspacioDetalle?> BloquearDetalleAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaDetalle, Parametros((ClaveEspacio, clave)), transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<EspacioDetalle>(comando);
    }

    public async Task<EspacioDetalle> BloquearDetallePorIdAsync(DbTransaction transaccion, long espacioId, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaDetallePorId, Parametros((IdEspacio, espacioId)), transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleAsync<EspacioDetalle>(comando);
    }

    public async Task<List<EspacioDetalle>> BloquearDetallesAsync(
        DbTransaction transaccion,
        long espacioActualId,
        Guid claveNuevo,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaDetalles,
            Parametros((IdEspacio, espacioActualId), (ClaveEspacio, claveNuevo)),
            transaccion,
            cancellationToken: cancellationToken);
        return (await transaccion.Connection!.QueryAsync<EspacioDetalle>(comando)).AsList();
    }

    public async Task MarcarOcupadoAsync(DbTransaction transaccion, long espacioId, bool ocupado, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ActualizacionOcupado,
            Parametros((E.Ocupado, ocupado), (IdEspacio, espacioId)),
            transaccion,
            cancellationToken: cancellationToken);
        await transaccion.Connection!.ExecuteAsync(comando);
    }
}
