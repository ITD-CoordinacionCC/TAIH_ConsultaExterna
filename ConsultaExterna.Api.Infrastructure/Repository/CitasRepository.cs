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

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class CitasRepository : Repository<Cita>, ICitasRepository
{
    private static readonly Columna Desde = new("desde", DbType.Date);
    private static readonly Columna Hasta = new("hasta", DbType.Date);
    private static readonly Columna ClaveEspecialidadFiltro = new("clave_especialidad", DbType.Guid);

    /// <summary>Una especialidad opcional se filtra con <c>@clave_especialidad IS NULL</c>, sin armar SQL distinto.</summary>
    private static readonly string ConsultaIndicadores =
        $"SELECT s.{ColumnasComunes.Clave.Nombre} AS {nameof(CitaIndicador.ClaveEspecialidad)}, " +
        $"s.{Especialidad.Columnas.Nombre.Nombre} AS {nameof(CitaIndicador.Especialidad)}, " +
        $"ci.{C.Estado.Nombre}, h.{H.Fecha.Nombre}, ci.{C.AgendadaEn.Nombre}, ci.{C.LlegadaEn.Nombre}, " +
        $"co.{Consulta.Columnas.InicioEn.Nombre} AS {nameof(CitaIndicador.InicioConsultaEn)} " +
        $"FROM {Cita.Tabla} ci JOIN {UnionesEspacio.Tablas} ON e.{ColumnasComunes.Id.Nombre} = ci.{C.EspacioId.Nombre} " +
        $"LEFT JOIN {Consulta.Tabla} co ON co.{Consulta.Columnas.CitaId.Nombre} = ci.{ColumnasComunes.Id.Nombre} " +
        $"WHERE h.{H.Fecha.Nombre} BETWEEN @{Desde.Nombre} AND @{Hasta.Nombre} " +
        $"AND (@{ClaveEspecialidadFiltro.Nombre} IS NULL OR s.{ColumnasComunes.Clave.Nombre} = @{ClaveEspecialidadFiltro.Nombre})";

    private static readonly Columna IdCita = new("id_cita", DbType.Int64);

    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    private static readonly string SeleccionAgendadas =
        $"SELECT ci.{Clave}, {UnionesEspacio.Datos} " +
        $"FROM {Cita.Tabla} ci JOIN {UnionesEspacio.Tablas} ON e.{Id} = ci.{C.EspacioId.Nombre} " +
        $"WHERE ci.{C.ClavePaciente.Nombre} = @{C.ClavePaciente.Nombre} AND ci.{C.Estado.Nombre} = @{C.Estado.Nombre} ";

    private static readonly string OrdenAgendadas = $"ORDER BY h.{H.Fecha.Nombre}, e.{E.HoraInicio.Nombre}";

    private static readonly string ConsultaAgendadas = SeleccionAgendadas + OrdenAgendadas;

    private static readonly string ConsultaAgendadasDelDia =
        $"{SeleccionAgendadas}AND h.{H.Fecha.Nombre} = @{H.Fecha.Nombre} {OrdenAgendadas}";

    private static readonly string ConsultaDePaciente =
        $"SELECT ci.{Clave}, h.{H.Fecha.Nombre}, e.{E.HoraInicio.Nombre}, " +
        $"s.{Especialidad.Columnas.Nombre.Nombre} AS {nameof(CitaDePaciente.Especialidad)}, " +
        $"ci.{C.Estado.Nombre}, ci.{C.LlegadaEn.Nombre} " +
        $"FROM {Cita.Tabla} ci JOIN {UnionesEspacio.Tablas} ON e.{Id} = ci.{C.EspacioId.Nombre} " +
        $"WHERE ci.{C.ClavePaciente.Nombre} = @{C.ClavePaciente.Nombre} {OrdenAgendadas}";

    private static readonly string ConsultaAgenda =
        $"SELECT ci.{Clave}, e.{E.HoraInicio.Nombre}, e.{E.HoraFin.Nombre}, ci.{C.NombrePaciente.Nombre}, " +
        $"ci.{C.ClavePaciente.Nombre}, " +
        $"c.{Clave} AS {nameof(CitaAgenda.ClaveConsultorio)}, " +
        $"c.{Consultorio.Columnas.Nombre.Nombre} AS {nameof(CitaAgenda.NombreConsultorio)}, " +
        $"ci.{C.Estado.Nombre}, ci.{C.LlegadaEn.Nombre}, co.{Clave} AS {nameof(CitaAgenda.ClaveConsulta)}, " +
        $"co.{Consulta.Columnas.Tipo.Nombre} AS {nameof(CitaAgenda.TipoConsulta)} " +
        $"FROM {Cita.Tabla} ci JOIN {UnionesEspacio.Tablas} ON e.{Id} = ci.{C.EspacioId.Nombre} " +
        $"LEFT JOIN {Consulta.Tabla} co ON co.{Consulta.Columnas.CitaId.Nombre} = ci.{Id} " +
        $"WHERE u.{Clave} = @{Clave} AND h.{H.Fecha.Nombre} = @{H.Fecha.Nombre} " +
        $"AND ci.{C.Estado.Nombre} <> @{C.Estado.Nombre} ORDER BY e.{E.HoraInicio.Nombre}";

    private static readonly string ConsultaConFecha =
        $"SELECT ci.{Id}, ci.{Clave}, ci.{C.Estado.Nombre}, h.{H.Fecha.Nombre} " +
        $"FROM {Cita.Tabla} ci JOIN {Espacio.Tabla} e ON e.{Id} = ci.{C.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"WHERE ci.{Clave} = @{Clave} FOR UPDATE OF ci";

    private static readonly string ConsultaParaConsulta =
        $"SELECT ci.{Id}, ci.{Clave}, ci.{C.Estado.Nombre}, u.{Clave} AS {nameof(CitaParaConsulta.ClaveUsuarioMedico)}, " +
        $"EXISTS (SELECT 1 FROM {Consulta.Tabla} co WHERE co.{Consulta.Columnas.CitaId.Nombre} = ci.{Id}) " +
        $"AS {nameof(CitaParaConsulta.TieneConsulta)} " +
        $"FROM {Cita.Tabla} ci JOIN {Espacio.Tabla} e ON e.{Id} = ci.{C.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"WHERE ci.{Clave} = @{Clave} FOR UPDATE OF ci";

    private static readonly string ActualizacionEstado =
        $"UPDATE {Cita.Tabla} SET {C.Estado.Nombre} = @{C.Estado.Nombre} WHERE {Id} = @{IdCita.Nombre}";

    private static readonly string ActualizacionEspacio =
        $"UPDATE {Cita.Tabla} SET {C.EspacioId.Nombre} = @{C.EspacioId.Nombre} WHERE {Id} = @{IdCita.Nombre}";

    private static readonly string ActualizacionCancelacion =
        $"UPDATE {Cita.Tabla} SET {C.Estado.Nombre} = @{C.Estado.Nombre}, {C.MotivoCancelacion.Nombre} = @{C.MotivoCancelacion.Nombre}, " +
        $"{C.CanceladaEn.Nombre} = @{C.CanceladaEn.Nombre} WHERE {Id} = @{IdCita.Nombre}";

    private static readonly string ActualizacionLlegada =
        $"UPDATE {Cita.Tabla} SET {C.Estado.Nombre} = @{C.Estado.Nombre}, {C.LlegadaEn.Nombre} = @{C.LlegadaEn.Nombre} " +
        $"WHERE {Id} = @{IdCita.Nombre}";

    public async Task<List<CitaDetalle>> ListarAgendadasAsync(
        DbConnection conexion,
        Guid clavePaciente,
        DateOnly? fecha,
        CancellationToken cancellationToken)
    {
        // Sin fecha, el parámetro sobra y la consulta no lo usa.
        var comando = new CommandDefinition(
            fecha is null ? ConsultaAgendadas : ConsultaAgendadasDelDia,
            Parametros((C.ClavePaciente, clavePaciente), (C.Estado, nameof(EstadoCita.Agendada)), (H.Fecha, fecha)),
            cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<CitaDetalle>(comando)).AsList();
    }

    public async Task<List<CitaDePaciente>> ListarDePacienteAsync(
        DbConnection conexion,
        Guid clavePaciente,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaDePaciente,
            Parametros((C.ClavePaciente, clavePaciente)),
            cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<CitaDePaciente>(comando)).AsList();
    }

    public async Task<List<CitaAgenda>> ListarAgendaAsync(
        DbConnection conexion,
        Guid claveUsuario,
        DateOnly fecha,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaAgenda,
            Parametros((Usuario.Columnas.Clave, claveUsuario), (H.Fecha, fecha), (C.Estado, nameof(EstadoCita.Cancelada))),
            cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<CitaAgenda>(comando)).AsList();
    }

    public async Task<CitaConFecha?> BloquearConFechaAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaConFecha,
            Parametros((ColumnasComunes.Clave, clave)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<CitaConFecha>(comando);
    }

    public async Task<CitaParaConsulta?> BloquearParaConsultaAsync(
        DbTransaction transaccion,
        Guid clave,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaParaConsulta,
            Parametros((ColumnasComunes.Clave, clave)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<CitaParaConsulta>(comando);
    }

    public async Task CambiarEstadoAsync(DbTransaction transaccion, long citaId, EstadoCita estado, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ActualizacionEstado,
            Parametros((C.Estado, estado.ToString()), (IdCita, citaId)),
            transaccion,
            cancellationToken: cancellationToken);
        await transaccion.Connection!.ExecuteAsync(comando);
    }

    public async Task CambiarEspacioAsync(DbTransaction transaccion, long citaId, long espacioId, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ActualizacionEspacio,
            Parametros((C.EspacioId, espacioId), (IdCita, citaId)),
            transaccion,
            cancellationToken: cancellationToken);
        await transaccion.Connection!.ExecuteAsync(comando);
    }

    public async Task CancelarAsync(
        DbTransaction transaccion,
        long citaId,
        string motivo,
        DateTimeOffset canceladaEn,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ActualizacionCancelacion,
            Parametros(
                (C.Estado, nameof(EstadoCita.Cancelada)),
                (C.MotivoCancelacion, motivo),
                (C.CanceladaEn, canceladaEn),
                (IdCita, citaId)),
            transaccion,
            cancellationToken: cancellationToken);
        await transaccion.Connection!.ExecuteAsync(comando);
    }

    public async Task RegistrarLlegadaAsync(
        DbTransaction transaccion,
        long citaId,
        DateTimeOffset llegadaEn,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ActualizacionLlegada,
            Parametros((C.Estado, nameof(EstadoCita.EnEspera)), (C.LlegadaEn, llegadaEn), (IdCita, citaId)),
            transaccion,
            cancellationToken: cancellationToken);
        await transaccion.Connection!.ExecuteAsync(comando);
    }

    public async Task<List<CitaIndicador>> ListarParaIndicadoresAsync(
        DbConnection conexion,
        FiltroIndicadores filtro,
        CancellationToken cancellationToken)
    {
        var parametros = Parametros((Desde, filtro.Desde), (Hasta, filtro.Hasta), (ClaveEspecialidadFiltro, filtro.ClaveEspecialidad));
        var comando = new CommandDefinition(ConsultaIndicadores, parametros, cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<CitaIndicador>(comando)).AsList();
    }
}
