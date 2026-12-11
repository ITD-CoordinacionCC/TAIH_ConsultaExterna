using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarHistorial;

/// <summary>Junta las filas de cada consulta, que llegan seguidas y en orden, con sus diagnósticos y sus estudios.</summary>
public sealed class ConsultarHistorialHandler(IConexionesBaseDatos conexiones, IConsultasRepository consultas)
    : IRequestHandler<ConsultarHistorialQuery, Resultado<List<ConsultaHistorialResponse>>>
{
    public async Task<Resultado<List<ConsultaHistorialResponse>>> Handle(ConsultarHistorialQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var historial = await consultas.ListarHistorialAsync(conexion, query.ClavePaciente, query.Pagina, cancellationToken);
        return Resultado<List<ConsultaHistorialResponse>>.Exito([.. historial.Filas
            .GroupBy(fila => fila.Clave)
            .Select(consulta => AConsulta([.. consulta], historial.Estudios))]);
    }

    private static ConsultaHistorialResponse AConsulta(List<FilaHistorial> filas, List<EstudioDeConsulta> estudios) => new(
        filas[0].Clave,
        filas[0].InicioEn,
        filas[0].NombreMedico,
        filas[0].Estado,
        [.. filas
            .Where(fila => fila.TipoDiagnostico is not null)
            .Select(fila => new DiagnosticoHistorialResponse(fila.CodigoCie10!, fila.DescripcionCie10!, fila.TipoDiagnostico!.Value))],
        filas[0].AReceta())
    {
        EstudiosSolicitados = [.. estudios.Where(estudio => estudio.ClaveConsulta == filas[0].Clave).Select(estudio => estudio.AEstudio())],
    };
}
