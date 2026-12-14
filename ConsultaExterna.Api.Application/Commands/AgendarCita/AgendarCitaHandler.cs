using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.AgendarCita;

public sealed class AgendarCitaHandler(
    DatosCita datos,
    ITrabajoSocialCliente trabajoSocial,
    INotificadorDisponibilidad notificador,
    IRelojHospital reloj) : IRequestHandler<AgendarCitaCommand, Resultado<CitaResponse>>
{
    public async Task<Resultado<CitaResponse>> Handle(AgendarCitaCommand comando, CancellationToken cancellationToken)
    {
        // Trabajo Social se consulta antes de abrir la transacción, para no bloquear el espacio
        // mientras se espera su respuesta. No se confía en lo que mostró la pantalla.
        var paciente = await VerificarPacienteAsync(comando.ClavePaciente, cancellationToken);
        if (!paciente.EsExito)
        {
            return Resultado<CitaResponse>.Fallo(paciente.Falla!.Value, paciente.Errores);
        }

        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        // El bloqueo del espacio evita que dos solicitudes simultáneas lo ocupen.
        var espacio = await datos.Espacios.BloquearDetalleAsync(transaccion, comando.ClaveEspacio, cancellationToken);
        var rechazo = ReglasCita.Rechazar(espacio, reloj.AhoraLocal())
            ?? await RevisarSolicitudAsync(transaccion, comando, espacio!, cancellationToken);
        if (rechazo is not null)
        {
            return Resultado<CitaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var cita = new Cita
        {
            EspacioId = espacio!.Id,
            ClavePaciente = paciente.Valor!.Clave,
            NombrePaciente = paciente.Valor.NombreCompleto,
            Motivo = comando.Motivo.Trim(),
            Estado = nameof(EstadoCita.Agendada),
            AgendadaEn = reloj.AhoraUtc(),
        };
        var insertada = await datos.Citas.InsertarAsync(transaccion, cita, cancellationToken);
        if (comando.ClaveSolicitud is { } claveSolicitud)
        {
            await datos.Solicitudes.LigarCitaAsync(transaccion, claveSolicitud, insertada.Id, cancellationToken);
        }

        await datos.Espacios.MarcarOcupadoAsync(transaccion, espacio.Id, true, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        await notificador.NotificarAsync([MapeoCitas.Disponibilidad(espacio, libre: false)], cancellationToken);

        return Resultado<CitaResponse>.Exito(MapeoCitas.Cita(insertada.Clave, espacio));
    }

    /// <summary>
    /// Si la cita atiende una solicitud de otro módulo, la bloquea y dice por qué no puede atenderla;
    /// <c>null</c> si no atiende ninguna o si puede atenderla.
    /// </summary>
    private async Task<Rechazo?> RevisarSolicitudAsync(
        DbTransaction transaccion,
        AgendarCitaCommand comando,
        EspacioDetalle espacio,
        CancellationToken cancellationToken) =>
        comando.ClaveSolicitud is { } clave
            ? ReglasSolicitudCita.Rechazar(
                await datos.Solicitudes.BloquearParaCitaAsync(transaccion, clave, cancellationToken),
                comando.ClavePaciente,
                espacio.Especialidad)
            : null;

    /// <summary>El paciente según Trabajo Social, o la falla si no existe, no responde o no tiene vigencia.</summary>
    private async Task<Resultado<Paciente>> VerificarPacienteAsync(Guid clave, CancellationToken cancellationToken)
    {
        var resultado = await trabajoSocial.ObtenerPorClaveAsync(clave, cancellationToken);
        return resultado.EsExito && !resultado.Valor!.VigenciaDerechos.Vigente
            ? Resultado<Paciente>.Fallo(TipoFalla.Validacion, [MensajesError.PacienteSinVigencia])
            : resultado;
    }
}
