using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarIndicadores;

/// <summary>
/// Agrupa por especialidad las citas cuya fecha cae en el rango, en orden alfabético. La espera se
/// promedia en las citas cuya consulta se inició; los días de anticipación, en todas las citas del
/// rango, con la fecha local en que se agendaron.
/// </summary>
public sealed class ConsultarIndicadoresHandler(
    IConexionesBaseDatos conexiones,
    ICitasRepository citas,
    IRelojHospital reloj) : IRequestHandler<ConsultarIndicadoresQuery, Resultado<List<IndicadoresEspecialidadResponse>>>
{
    private const int Decimales = 1;

    public async Task<Resultado<List<IndicadoresEspecialidadResponse>>> Handle(
        ConsultarIndicadoresQuery query,
        CancellationToken cancellationToken)
    {
        var errores = Errores(query);
        if (errores.Count > 0)
        {
            return Resultado<List<IndicadoresEspecialidadResponse>>.Fallo(TipoFalla.Validacion, errores);
        }

        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var delRango = await citas.ListarParaIndicadoresAsync(
            conexion, new FiltroIndicadores(query.Desde, query.Hasta, query.ClaveEspecialidad), cancellationToken);
        return Resultado<List<IndicadoresEspecialidadResponse>>.Exito([.. delRango
            .GroupBy(cita => (cita.ClaveEspecialidad, cita.Especialidad))
            .OrderBy(grupo => grupo.Key.Especialidad, StringComparer.Ordinal)
            .Select(grupo => Indicadores(grupo.Key.ClaveEspecialidad, grupo.Key.Especialidad, [.. grupo]))]);
    }

    /// <summary>El inicio no puede ser posterior al fin, y el rango abarca a lo más <see cref="Limites.DiasIndicadores"/> días.</summary>
    private static List<string> Errores(ConsultarIndicadoresQuery query) =>
    [
        .. new List<(bool Falla, string Mensaje)>
        {
            (query.Desde > query.Hasta, MensajesError.RangoInvertido),
            (query.Hasta.DayNumber - query.Desde.DayNumber >= Limites.DiasIndicadores, MensajesError.RangoExcedido),
        }.Where(regla => regla.Falla).Select(regla => regla.Mensaje),
    ];

    private IndicadoresEspecialidadResponse Indicadores(Guid clave, string especialidad, List<CitaIndicador> delGrupo)
    {
        var esperas = delGrupo
            .Where(cita => cita.InicioConsultaEn is not null && cita.LlegadaEn is not null)
            .Select(cita => (decimal)(cita.InicioConsultaEn!.Value - cita.LlegadaEn!.Value).TotalMinutes)
            .ToList();
        var anticipaciones = delGrupo
            .Select(cita => (decimal)(cita.Fecha.DayNumber - DateOnly.FromDateTime(reloj.ALocal(cita.AgendadaEn)).DayNumber))
            .ToList();
        return new IndicadoresEspecialidadResponse(
            clave,
            especialidad,
            Promedio(esperas),
            Promedio(anticipaciones),
            delGrupo.Count(cita => cita.Estado == nameof(EstadoCita.Atendida)),
            delGrupo.Count(cita => cita.Estado == nameof(EstadoCita.Cancelada)));
    }

    private static decimal? Promedio(List<decimal> valores) =>
        valores.Count == 0 ? null : Math.Round(valores.Average(), Decimales, MidpointRounding.AwayFromZero);
}
