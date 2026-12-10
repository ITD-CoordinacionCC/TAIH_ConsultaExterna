using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RegistrarDiagnostico;

/// <summary>
/// La consulta se bloquea mientras se revisa y se guarda el diagnóstico, para que dos registros
/// simultáneos no dejen dos principales ni el mismo código dos veces. No notifica por el socket.
/// </summary>
public sealed class RegistrarDiagnosticoHandler(DatosDiagnostico datos, IRelojHospital reloj)
    : IRequestHandler<RegistrarDiagnosticoCommand, Resultado<DiagnosticoResponse>>
{
    public async Task<Resultado<DiagnosticoResponse>> Handle(RegistrarDiagnosticoCommand comando, CancellationToken cancellationToken)
    {
        await using var conexion = await datos.Conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        var consulta = await datos.Consultas.BloquearParaDiagnosticoAsync(transaccion, comando.ClaveConsulta, cancellationToken);
        var nuevo = comando.Diagnostico;
        var rechazo = ReglasDiagnostico.RechazarConsulta(consulta, comando.ClaveUsuarioMedico);
        if (rechazo is not null)
        {
            return Resultado<DiagnosticoResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var cie10 = await datos.Cie10.BuscarParaDiagnosticoAsync(transaccion, nuevo.CodigoCie10, consulta!.Id, cancellationToken);
        rechazo = ReglasDiagnostico.RechazarCodigo(cie10, nuevo.Tipo);
        if (rechazo is not null)
        {
            return Resultado<DiagnosticoResponse>.Fallo(rechazo.Falla, [rechazo.Mensaje]);
        }

        var diagnostico = new Diagnostico
        {
            ConsultaId = consulta.Id,
            Cie10Id = cie10!.Id,
            Tipo = nuevo.Tipo.ToString(),
            Certeza = nuevo.Certeza.ToString(),
            Observaciones = nuevo.Observaciones,
            RegistradoEn = reloj.AhoraUtc(),
        };
        var insertado = await datos.Diagnosticos.InsertarAsync(transaccion, diagnostico, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return Resultado<DiagnosticoResponse>.Exito(new DiagnosticoResponse(
            insertado.Clave, consulta.Clave, cie10.Codigo, cie10.Descripcion, nuevo.Tipo, nuevo.Certeza, nuevo.Observaciones));
    }
}
