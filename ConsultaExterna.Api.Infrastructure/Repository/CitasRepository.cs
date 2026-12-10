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
    private static readonly Columna IdCita = new("id_cita", DbType.Int64);

    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    private static readonly string ConsultaAgendadas =
        $"SELECT ci.{Clave}, {UnionesEspacio.Datos} " +
        $"FROM {Cita.Tabla} ci JOIN {UnionesEspacio.Tablas} ON e.{Id} = ci.{C.EspacioId.Nombre} " +
        $"WHERE ci.{C.ClavePaciente.Nombre} = @{C.ClavePaciente.Nombre} AND ci.{C.Estado.Nombre} = @{C.Estado.Nombre} " +
        $"ORDER BY h.{H.Fecha.Nombre}, e.{E.HoraInicio.Nombre}";

    private static readonly string ActualizacionEspacio =
        $"UPDATE {Cita.Tabla} SET {C.EspacioId.Nombre} = @{C.EspacioId.Nombre} WHERE {Id} = @{IdCita.Nombre}";

    public async Task<List<CitaDetalle>> ListarAgendadasAsync(
        DbConnection conexion,
        Guid clavePaciente,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaAgendadas,
            Parametros((C.ClavePaciente, clavePaciente), (C.Estado, nameof(EstadoCita.Agendada))),
            cancellationToken: cancellationToken);
        return (await conexion.QueryAsync<CitaDetalle>(comando)).AsList();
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
}
