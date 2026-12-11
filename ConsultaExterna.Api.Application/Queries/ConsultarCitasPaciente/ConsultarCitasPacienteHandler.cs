using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarCitasPaciente;

public sealed class ConsultarCitasPacienteHandler(IConexionesBaseDatos conexiones, ICitasRepository citas)
    : IRequestHandler<ConsultarCitasPacienteQuery, Resultado<List<CitaPacienteResponse>>>
{
    public async Task<Resultado<List<CitaPacienteResponse>>> Handle(ConsultarCitasPacienteQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var delPaciente = await citas.ListarDePacienteAsync(conexion, query.ClavePaciente, cancellationToken);
        return Resultado<List<CitaPacienteResponse>>.Exito(delPaciente.ConvertAll(cita => new CitaPacienteResponse(
            cita.Clave, cita.Fecha, cita.HoraInicio, cita.Especialidad, cita.Estado, cita.LlegadaEn is not null)));
    }
}
