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
        var rechazo = ReglasCita.Rechazar(espacio, reloj.AhoraLocal());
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
        await datos.Espacios.MarcarOcupadoAsync(transaccion, espacio.Id, true, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        await notificador.NotificarAsync([Disponibilidad(espacio)], cancellationToken);

        return Resultado<CitaResponse>.Exito(new CitaResponse
        {
            Clave = insertada.Clave,
            Fecha = espacio.Fecha,
            HoraInicio = espacio.HoraInicio,
            HoraFin = espacio.HoraFin,
            Medico = new MedicoResponse(espacio.ClaveMedico, espacio.NombreMedico, espacio.Especialidad),
            Consultorio = new ConsultorioResponse(espacio.ClaveConsultorio, espacio.NombreConsultorio),
        });
    }

    /// <summary>El paciente según Trabajo Social, o la falla si no existe, no responde o no tiene vigencia.</summary>
    private async Task<Resultado<Paciente>> VerificarPacienteAsync(Guid clave, CancellationToken cancellationToken)
    {
        var resultado = await trabajoSocial.ObtenerPorClaveAsync(clave, cancellationToken);
        return resultado.EsExito && !resultado.Valor!.VigenciaDerechos.Vigente
            ? Resultado<Paciente>.Fallo(TipoFalla.Validacion, [MensajesError.PacienteSinVigencia])
            : resultado;
    }

    /// <summary>El espacio que se acaba de ocupar, como lo anuncia el socket.</summary>
    private static DisponibilidadEspacioResponse Disponibilidad(EspacioDetalle espacio) => new()
    {
        ClaveEspacio = espacio.Clave,
        ClaveMedico = espacio.ClaveMedico,
        ClaveConsultorio = espacio.ClaveConsultorio,
        Especialidad = espacio.Especialidad,
        Fecha = espacio.Fecha,
        Hora = espacio.HoraInicio,
        Libre = false,
    };
}
