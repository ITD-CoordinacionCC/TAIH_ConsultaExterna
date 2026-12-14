using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarSolicitudCita;

public sealed class ConsultarSolicitudCitaHandler(IConexionesBaseDatos conexiones, ISolicitudesCitaRepository solicitudes)
    : IRequestHandler<ConsultarSolicitudCitaQuery, Resultado<SolicitudCitaResponse>>
{
    public async Task<Resultado<SolicitudCitaResponse>> Handle(ConsultarSolicitudCitaQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var leida = await solicitudes.LeerPorFolioAsync(conexion, query.Folio, cancellationToken);
        return leida is null
            ? Resultado<SolicitudCitaResponse>.Fallo(TipoFalla.NoEncontrado, [MensajesError.SolicitudCitaNoEncontrada])
            : Resultado<SolicitudCitaResponse>.Exito(new SolicitudCitaResponse(
                leida.Folio,
                leida.FechaCita is null ? EstadoSolicitudCita.Solicitada : EstadoSolicitudCita.Programada,
                leida.FechaCita));
    }
}
