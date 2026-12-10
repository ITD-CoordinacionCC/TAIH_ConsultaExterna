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

public sealed class RecetasRepository : Repository<Receta>, IRecetasRepository
{
    private static readonly Columna IdConsulta = new("id_consulta", DbType.Int64);
    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    private static readonly string ConsultaParaReceta =
        $"SELECT ci.{Cita.Columnas.ClavePaciente.Nombre}, m.{Clave} AS {nameof(Domain.POCOS.ConsultaParaReceta.ClaveMedico)}, " +
        $"m.{Medico.Columnas.CedulaProfesional.Nombre} AS {nameof(Domain.POCOS.ConsultaParaReceta.CedulaMedico)}, " +
        $"co.{CO.FolioNota.Nombre}, EXISTS (SELECT 1 FROM {Receta.Tabla} r " +
        $"WHERE r.{Receta.Columnas.ConsultaId.Nombre} = co.{Id}) AS {nameof(Domain.POCOS.ConsultaParaReceta.TieneReceta)} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"WHERE co.{Id} = @{IdConsulta.Nombre}";

    public async Task<ConsultaParaReceta> LeerConsultaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaParaReceta, Parametros((IdConsulta, consultaId)), transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleAsync<ConsultaParaReceta>(comando);
    }
}
