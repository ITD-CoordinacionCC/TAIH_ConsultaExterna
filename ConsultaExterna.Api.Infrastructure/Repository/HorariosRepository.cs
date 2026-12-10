using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;
using H = ConsultaExterna.Api.Domain.Entidades.HorarioAtencion.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class HorariosRepository : Repository<HorarioAtencion>, IHorariosRepository
{
    /// <summary>Dos horarios se traslapan si, en la misma fecha, cada uno empieza antes de que termine el otro.</summary>
    private static readonly string ConsultaTraslapes =
        $"SELECT COALESCE(bool_or({H.MedicoId.Nombre} = @{H.MedicoId.Nombre}), false) AS {nameof(Traslapes.Medico)}, " +
        $"COALESCE(bool_or({H.ConsultorioId.Nombre} = @{H.ConsultorioId.Nombre}), false) AS {nameof(Traslapes.Consultorio)} " +
        $"FROM {HorarioAtencion.Tabla} " +
        $"WHERE {H.Fecha.Nombre} = @{H.Fecha.Nombre} " +
        $"AND ({H.MedicoId.Nombre} = @{H.MedicoId.Nombre} OR {H.ConsultorioId.Nombre} = @{H.ConsultorioId.Nombre}) " +
        $"AND {H.HoraInicio.Nombre} < @{H.HoraFin.Nombre} AND {H.HoraFin.Nombre} > @{H.HoraInicio.Nombre}";

    public async Task<Traslapes> BuscarTraslapesAsync(
        DbTransaction transaccion,
        HorarioAtencion horario,
        CancellationToken cancellationToken)
    {
        var parametros = Parametros(
            (H.MedicoId, horario.MedicoId),
            (H.ConsultorioId, horario.ConsultorioId),
            (H.Fecha, horario.Fecha),
            (H.HoraInicio, horario.HoraInicio),
            (H.HoraFin, horario.HoraFin));
        var comando = new CommandDefinition(ConsultaTraslapes, parametros, transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleAsync<Traslapes>(comando);
    }
}
