using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.CerrarConsulta;

/// <summary>
/// La consulta se bloquea mientras se revisa, se envía a Expediente Clínico y se guarda el cierre,
/// para que nadie registre algo en ella que la nota no lleve. Primero se envía y después se guarda:
/// si Expediente falla, la transacción se deshace sin haber escrito nada. La consulta pasa a
/// <c>Cerrada</c> y la cita a <c>Atendida</c> en la misma transacción. Si el guardado falla después
/// del envío, el reintento manda el mismo folio y Expediente no duplica la nota. No cambia la
/// disponibilidad de ningún espacio, así que no notifica.
/// </summary>
public sealed class CerrarConsultaHandler(DatosCierre datos, IRelojHospital reloj)
    : IRequestHandler<CerrarConsultaCommand, Resultado<ConsultaCerradaResponse>>
{
    public async Task<Resultado<ConsultaCerradaResponse>> Handle(CerrarConsultaCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var consulta = await datos.Consultas.BloquearParaRegistroAsync(transaccion, comando.ClaveConsulta, cancellationToken);
        var rechazo = ReglasConsultaAbierta.Rechazar(consulta, comando.ClaveUsuarioMedico);
        if (rechazo is not null)
        {
            return Resultado<ConsultaCerradaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var nota = await datos.Consultas.LeerNotaAsync(transaccion, consulta!.Id, cancellationToken);
        var cerradaEn = reloj.AhoraUtc();
        var cierreLocal = reloj.ALocal(cerradaEn);
        rechazo = ReglasCierre.Rechazar(nota, comando.Cierre, DateOnly.FromDateTime(cierreLocal));
        if (rechazo is not null)
        {
            return Resultado<ConsultaCerradaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var envio = await datos.Expediente.RegistrarNotaAsync(
            new NotaExpediente(nota, comando.Cierre.PlanManejo, reloj.ALocal(nota.InicioEn), cierreLocal), cancellationToken);
        if (!envio.EsExito)
        {
            return Resultado<ConsultaCerradaResponse>.Fallo(envio.Falla!.Value, envio.Errores);
        }

        await datos.Consultas.CerrarAsync(
            transaccion, consulta.Id, new CierreConsulta(comando.Cierre, envio.Valor!, cerradaEn), cancellationToken);
        await datos.Citas.CambiarEstadoAsync(transaccion, nota.CitaId, EstadoCita.Atendida, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return Resultado<ConsultaCerradaResponse>.Exito(
            new ConsultaCerradaResponse(consulta.Clave, EstadoConsulta.Cerrada, envio.Valor!, cerradaEn.UtcDateTime));
    }
}
