using System.Data;
using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;
using CO = ConsultaExterna.Api.Domain.Entidades.Consulta.Columnas;
using E = ConsultaExterna.Api.Domain.Entidades.Espacio.Columnas;
using H = ConsultaExterna.Api.Domain.Entidades.HorarioAtencion.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class SolicitudesEstudioRepository : Repository<SolicitudEstudio>, ISolicitudesEstudioRepository
{
    private static readonly Columna IdConsulta = new("id_consulta", DbType.Int64);
    private static readonly string Id = ColumnasComunes.Id.Nombre;

    private static readonly string ConsultaParaEstudio =
        $"SELECT ci.{Cita.Columnas.ClavePaciente.Nombre}, m.{ColumnasComunes.Clave.Nombre} AS {nameof(Domain.POCOS.ConsultaParaEstudio.ClaveMedico)}, " +
        $"u.{Usuario.Columnas.Nombre.Nombre} AS {nameof(Domain.POCOS.ConsultaParaEstudio.NombreMedico)}, " +
        $"m.{Medico.Columnas.CedulaProfesional.Nombre} AS {nameof(Domain.POCOS.ConsultaParaEstudio.CedulaMedico)} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"WHERE co.{Id} = @{IdConsulta.Nombre}";

    private static readonly string Estudio =
        $"SELECT {ColumnasComunes.Clave.Nombre}, {SolicitudEstudio.Columnas.TipoEstudio.Nombre}, {SolicitudEstudio.Columnas.RegionAnatomica.Nombre}, " +
        $"{SolicitudEstudio.Columnas.Prioridad.Nombre}, {SolicitudEstudio.Columnas.FolioImagenologia.Nombre} FROM {SolicitudEstudio.Tabla} " +
        $"WHERE {ColumnasComunes.Clave.Nombre} = @{ColumnasComunes.Clave.Nombre}";

    public async Task<EstudioLeido?> LeerAsync(DbConnection conexion, Guid clave, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(Estudio, Parametros((ColumnasComunes.Clave, clave)), cancellationToken: cancellationToken);
        return await conexion.QuerySingleOrDefaultAsync<EstudioLeido>(comando);
    }

    public async Task<ConsultaParaEstudio> LeerConsultaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaParaEstudio, Parametros((IdConsulta, consultaId)), transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleAsync<ConsultaParaEstudio>(comando);
    }
}
