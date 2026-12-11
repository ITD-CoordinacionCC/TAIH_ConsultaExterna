using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;
using Estudio = ConsultaExterna.Api.Domain.Entidades.SolicitudEstudio;

namespace ConsultaExterna.Api.Application.Commands.SolicitarEstudio;

/// <summary>
/// La consulta se bloquea mientras se revisa, se envía la solicitud a Imagenología y se guarda, para
/// que no se cierre a la mitad. La clave de la solicitud se genera antes del envío y viaja a
/// Imagenología, para que un reintento con la misma clave no la duplique. Primero se envía y después
/// se guarda: si Imagenología la rechaza o no responde, la transacción se deshace sin haber escrito
/// nada. Una consulta puede tener varios estudios. No notifica por el socket.
/// </summary>
public sealed class SolicitarEstudioHandler(DatosEstudio datos, IRelojHospital reloj)
    : IRequestHandler<SolicitarEstudioCommand, Resultado<SolicitudEstudioResponse>>
{
    public async Task<Resultado<SolicitudEstudioResponse>> Handle(SolicitarEstudioCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var consulta = await datos.Consultas.BloquearParaRegistroAsync(transaccion, comando.ClaveConsulta, cancellationToken);
        var rechazo = ReglasConsultaAbierta.Rechazar(consulta, comando.ClaveUsuarioMedico);
        if (rechazo is not null)
        {
            return Resultado<SolicitudEstudioResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var paraEstudio = await datos.Estudios.LeerConsultaAsync(transaccion, consulta!.Id, cancellationToken);
        var solicitadaEn = reloj.AhoraUtc();
        var clave = Guid.CreateVersion7(solicitadaEn);
        var envio = await datos.Imagenologia.SolicitarEstudioAsync(
            new EstudioImagenologia(clave, paraEstudio, comando.Estudio, solicitadaEn), cancellationToken);
        if (!envio.EsExito)
        {
            return Resultado<SolicitudEstudioResponse>.Fallo(envio.Falla!.Value, envio.Errores);
        }

        var estudio = comando.Estudio;
        await datos.Estudios.InsertarAsync(
            transaccion,
            new Estudio
            {
                Clave = clave,
                ConsultaId = consulta.Id,
                TipoEstudio = estudio.TipoEstudio.ToString(),
                RegionAnatomica = estudio.RegionAnatomica,
                JustificacionClinica = estudio.JustificacionClinica,
                Prioridad = estudio.Prioridad.ToString(),
                FolioImagenologia = envio.Valor!,
                SolicitadaEn = solicitadaEn,
            },
            cancellationToken);

        await transaccion.CommitAsync(cancellationToken);
        return Resultado<SolicitudEstudioResponse>.Exito(new SolicitudEstudioResponse(clave, consulta.Clave, envio.Valor!));
    }
}
