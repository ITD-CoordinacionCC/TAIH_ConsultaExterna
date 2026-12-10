using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarCitasPaciente;

public sealed class ListarCitasPacienteHandler(IConexionesBaseDatos conexiones, ICitasRepository citas)
    : IRequestHandler<ListarCitasPacienteQuery, Resultado<List<CitaResponse>>>
{
    public async Task<Resultado<List<CitaResponse>>> Handle(ListarCitasPacienteQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var agendadas = await citas.ListarAgendadasAsync(conexion, query.ClavePaciente, cancellationToken);
        return Resultado<List<CitaResponse>>.Exito(agendadas.ConvertAll(cita => new CitaResponse
        {
            Clave = cita.Clave,
            Fecha = cita.Fecha,
            HoraInicio = cita.HoraInicio,
            HoraFin = cita.HoraFin,
            Medico = new MedicoResponse(cita.ClaveMedico, cita.NombreMedico, cita.Especialidad),
            Consultorio = new ConsultorioResponse(cita.ClaveConsultorio, cita.NombreConsultorio),
        }));
    }
}
