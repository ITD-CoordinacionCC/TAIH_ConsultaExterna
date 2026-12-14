using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarSolicitudesPendientes;

public sealed class ListarSolicitudesPendientesHandler(IConexionesBaseDatos conexiones, ISolicitudesCitaRepository solicitudes)
    : IRequestHandler<ListarSolicitudesPendientesQuery, Resultado<List<SolicitudPendienteResponse>>>
{
    public async Task<Resultado<List<SolicitudPendienteResponse>>> Handle(
        ListarSolicitudesPendientesQuery query,
        CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var pendientes = await solicitudes.ListarPendientesAsync(conexion, cancellationToken);
        return Resultado<List<SolicitudPendienteResponse>>.Exito(pendientes.ConvertAll(solicitud => new SolicitudPendienteResponse(
            solicitud.Clave,
            solicitud.Folio,
            solicitud.ModuloOrigen,
            solicitud.FolioReferencia,
            solicitud.ClavePaciente,
            new EspecialidadResponse(solicitud.ClaveEspecialidad, solicitud.Especialidad),
            solicitud.FechaSugerida,
            solicitud.Motivo)));
    }
}
