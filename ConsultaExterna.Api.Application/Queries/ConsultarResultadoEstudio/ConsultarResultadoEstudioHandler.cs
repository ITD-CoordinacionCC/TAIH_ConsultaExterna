using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarResultadoEstudio;

/// <summary>
/// Lee el estudio de la réplica y pregunta a Imagenología por su folio. Cualquier médico lo puede
/// consultar, como el historial. No guarda nada: el estado y el informe siempre vienen de Imagenología.
/// </summary>
public sealed class ConsultarResultadoEstudioHandler(
    IConexionesBaseDatos conexiones,
    ISolicitudesEstudioRepository estudios,
    IImagenologiaCliente imagenologia)
    : IRequestHandler<ConsultarResultadoEstudioQuery, Resultado<ResultadoEstudioResponse>>
{
    public async Task<Resultado<ResultadoEstudioResponse>> Handle(ConsultarResultadoEstudioQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var estudio = await estudios.LeerAsync(conexion, query.ClaveEstudio, cancellationToken);
        if (estudio is null)
        {
            return Resultado<ResultadoEstudioResponse>.Fallo(TipoFalla.NoEncontrado, [MensajesError.EstudioNoEncontrado]);
        }

        var consulta = await imagenologia.ConsultarEstudioAsync(estudio.FolioImagenologia, cancellationToken);
        if (!consulta.EsExito)
        {
            return Resultado<ResultadoEstudioResponse>.Fallo(consulta.Falla!.Value, consulta.Errores);
        }

        var resultado = consulta.Valor!;
        return Resultado<ResultadoEstudioResponse>.Exito(new ResultadoEstudioResponse(
            estudio.Clave,
            estudio.TipoEstudio,
            estudio.RegionAnatomica,
            estudio.Prioridad,
            estudio.FolioImagenologia,
            resultado.Estado,
            resultado.FechaProgramada,
            resultado.FechaRealizacion,
            resultado.Informe));
    }
}
