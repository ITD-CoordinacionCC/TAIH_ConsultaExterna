using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.BuscarPaciente;

/// <summary>Los datos del paciente viven en Trabajo Social: este módulo no los guarda.</summary>
public sealed class BuscarPacienteHandler(ITrabajoSocialCliente trabajoSocial)
    : IRequestHandler<BuscarPacienteQuery, Resultado<PacienteResponse>>
{
    public async Task<Resultado<PacienteResponse>> Handle(BuscarPacienteQuery query, CancellationToken cancellationToken)
    {
        var resultado = await trabajoSocial.BuscarPorCurpAsync(query.Curp, cancellationToken);
        if (!resultado.EsExito)
        {
            return Resultado<PacienteResponse>.Fallo(resultado.Falla!.Value, resultado.Errores);
        }

        var paciente = resultado.Valor!;
        return Resultado<PacienteResponse>.Exito(new PacienteResponse(
            paciente.Clave,
            paciente.Curp,
            paciente.NombreCompleto,
            paciente.FechaNacimiento,
            paciente.Sexo,
            paciente.VigenciaDerechos.Vigente,
            paciente.VigenciaDerechos.VigenteHasta));
    }
}
