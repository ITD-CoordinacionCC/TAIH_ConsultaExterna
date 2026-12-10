using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.Enums;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.IniciarConsulta;

/// <summary>
/// Crea la consulta <c>Abierta</c> y pasa la cita a <c>EnConsulta</c> en una sola transacción. La
/// cita se bloquea mientras se revisa, para que dos solicitudes simultáneas no abran dos consultas.
/// No cambia la disponibilidad de ningún espacio, así que no notifica. La consulta recibe aquí el
/// folio de su nota, que el CU-19 envía a Expediente Clínico.
/// </summary>
public sealed class IniciarConsultaHandler(DatosConsulta datos, IRelojHospital reloj)
    : IRequestHandler<IniciarConsultaCommand, Resultado<ConsultaIniciadaResponse>>
{
    public async Task<Resultado<ConsultaIniciadaResponse>> Handle(IniciarConsultaCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var cita = await datos.Citas.BloquearParaConsultaAsync(transaccion, comando.ClaveCita, cancellationToken);
        var rechazo = ReglasConsulta.Rechazar(cita, comando.ClaveUsuarioMedico);
        if (rechazo is not null)
        {
            return Resultado<ConsultaIniciadaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var valoracion = comando.Valoracion;
        var signos = valoracion.Signos;
        var inicioEn = reloj.AhoraUtc();
        var numeroNota = await datos.Consultas.SiguienteNumeroNotaAsync(transaccion, cancellationToken);
        var consulta = new Consulta
        {
            CitaId = cita!.Id,
            Tipo = valoracion.Tipo.ToString(),
            MotivoConsulta = valoracion.MotivoConsulta,
            PadecimientoActual = valoracion.PadecimientoActual,
            TensionArterialSistolica = signos.TensionArterialSistolica,
            TensionArterialDiastolica = signos.TensionArterialDiastolica,
            FrecuenciaCardiaca = signos.FrecuenciaCardiaca,
            FrecuenciaRespiratoria = signos.FrecuenciaRespiratoria,
            Temperatura = signos.Temperatura,
            SaturacionOxigeno = signos.SaturacionOxigeno,
            PesoKg = signos.PesoKg,
            TallaCm = signos.TallaCm,
            ExploracionFisica = valoracion.ExploracionFisica,
            Estado = nameof(EstadoConsulta.Abierta),
            InicioEn = inicioEn,
            FolioNota = FoliosNota.Crear(reloj.ALocal(inicioEn).Year, numeroNota),
        };
        var insertada = await datos.Consultas.InsertarAsync(transaccion, consulta, cancellationToken);
        await datos.Citas.CambiarEstadoAsync(transaccion, cita.Id, EstadoCita.EnConsulta, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return Resultado<ConsultaIniciadaResponse>.Exito(
            new ConsultaIniciadaResponse(insertada.Clave, cita.Clave, EstadoConsulta.Abierta, inicioEn.UtcDateTime));
    }
}
