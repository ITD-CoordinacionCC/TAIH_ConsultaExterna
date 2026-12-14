using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.Enums;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RecibirSolicitudCita;

/// <summary>
/// Revisa la especialidad, la fecha sugerida y que el folio de referencia no se repita, y guarda la
/// solicitud con su folio. Se lee de la principal, porque la réplica puede ir atrasada.
/// </summary>
public sealed class RecibirSolicitudCitaHandler(
    IConexionesBaseDatos conexiones,
    ISolicitudesCitaRepository solicitudes,
    IRelojHospital reloj) : IRequestHandler<RecibirSolicitudCitaCommand, Resultado<SolicitudCitaResponse>>
{
    public async Task<Resultado<SolicitudCitaResponse>> Handle(RecibirSolicitudCitaCommand comando, CancellationToken cancellationToken)
    {
        var nueva = comando.Solicitud;
        await using var conexion = await conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var especialidadId = await solicitudes.LeerEspecialidadAsync(transaccion, nueva.Especialidad, cancellationToken);
        var duplicada = await solicitudes.ExisteAsync(transaccion, nueva.ModuloOrigen, nueva.FolioReferencia, cancellationToken);
        var rechazo = ReglasSolicitudRecibida.Rechazar(nueva, DateOnly.FromDateTime(reloj.AhoraLocal()), especialidadId, duplicada);
        if (rechazo is not null)
        {
            return Resultado<SolicitudCitaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var recibidaEn = reloj.AhoraUtc();
        var numero = await solicitudes.SiguienteNumeroAsync(transaccion, cancellationToken);
        var folio = FoliosNota.SolicitudCita(reloj.ALocal(recibidaEn).Year, numero);
        await solicitudes.InsertarAsync(
            transaccion,
            new SolicitudCita
            {
                Folio = folio,
                ModuloOrigen = nueva.ModuloOrigen,
                FolioReferencia = nueva.FolioReferencia,
                ClavePaciente = nueva.ClavePaciente,
                EspecialidadId = especialidadId!.Value,
                FechaSugerida = nueva.FechaSugerida,
                Motivo = nueva.Motivo,
                RecibidaEn = recibidaEn,
            },
            cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return Resultado<SolicitudCitaResponse>.Exito(new SolicitudCitaResponse(folio, EstadoSolicitudCita.Solicitada, null));
    }
}
