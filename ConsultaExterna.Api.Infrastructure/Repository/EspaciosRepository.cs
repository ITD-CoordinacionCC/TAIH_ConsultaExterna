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
        $"FROM {Espacio.Tabla} e " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{M.UsuarioId.Nombre} " +
        $"JOIN {Especialidad.Tabla} s ON s.{Id} = m.{M.EspecialidadId.Nombre} " +
        $"JOIN {Consultorio.Tabla} c ON c.{Id} = h.{H.ConsultorioId.Nombre} " +
        $"WHERE s.{Clave} = @{ClaveEspecialidad.Nombre} AND h.{H.Fecha.Nombre} = @{H.Fecha.Nombre} " +
        $"AND (@{ClaveMedico.Nombre} IS NULL OR m.{Clave} = @{ClaveMedico.Nombre}) " +
        $"AND NOT e.{E.Ocupado.Nombre} " +
        $"AND h.{H.Fecha.Nombre} + e.{E.HoraInicio.Nombre} > @{Ahora.Nombre} " +
        $"ORDER BY e.{E.HoraInicio.Nombre}, u.{Usuario.Columnas.Nombre.Nombre}";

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
}
