using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RegistrarAccionPreventiva;

/// <summary>
/// La consulta se bloquea mientras se revisa y se guarda la acción, para que no se cierre a la
/// mitad. Una consulta admite varias acciones. No notifica por el socket.
/// </summary>
public sealed class RegistrarAccionPreventivaHandler(DatosAccionPreventiva datos, IRelojHospital reloj)
    : IRequestHandler<RegistrarAccionPreventivaCommand, Resultado<AccionPreventivaResponse>>
{
    public async Task<Resultado<AccionPreventivaResponse>> Handle(RegistrarAccionPreventivaCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var consulta = await datos.Consultas.BloquearParaRegistroAsync(transaccion, comando.ClaveConsulta, cancellationToken);
        var rechazo = ReglasConsultaAbierta.Rechazar(consulta, comando.ClaveUsuarioMedico);
        if (rechazo is not null)
        {
            return Resultado<AccionPreventivaResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var accion = comando.Accion;
        var insertada = await datos.Acciones.InsertarAsync(transaccion, new AccionPreventiva
        {
            ConsultaId = consulta!.Id,
            Tipo = accion.Tipo.ToString(),
            Descripcion = accion.Descripcion,
            Resultado = accion.Resultado,
            RegistradaEn = reloj.AhoraUtc(),
        }, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return Resultado<AccionPreventivaResponse>.Exito(new AccionPreventivaResponse(
            insertada.Clave, consulta.Clave, accion.Tipo, accion.Descripcion, accion.Resultado));
    }
}
