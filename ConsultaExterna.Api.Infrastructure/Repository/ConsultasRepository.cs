using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;
using CO = ConsultaExterna.Api.Domain.Entidades.Consulta.Columnas;
using E = ConsultaExterna.Api.Domain.Entidades.Espacio.Columnas;
using H = ConsultaExterna.Api.Domain.Entidades.HorarioAtencion.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class ConsultasRepository : Repository<Consulta>, IConsultasRepository
{
    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    private static readonly string ConsultaParaRegistro =
        $"SELECT co.{Id}, co.{Clave}, co.{CO.Estado.Nombre}, co.{CO.Tipo.Nombre}, " +
        $"u.{Clave} AS {nameof(Domain.POCOS.ConsultaParaRegistro.ClaveUsuarioMedico)} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"WHERE co.{Clave} = @{Clave} FOR UPDATE OF co";

    public async Task<ConsultaParaRegistro?> BloquearParaRegistroAsync(
        DbTransaction transaccion,
        Guid clave,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaParaRegistro,
            Parametros((ColumnasComunes.Clave, clave)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<ConsultaParaRegistro>(comando);
    }
}
