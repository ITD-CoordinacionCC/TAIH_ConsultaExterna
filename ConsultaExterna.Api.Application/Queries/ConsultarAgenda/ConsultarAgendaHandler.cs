using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarAgenda;

public sealed class ConsultarAgendaHandler(IConexionesBaseDatos conexiones, ICitasRepository citas)
    : IRequestHandler<ConsultarAgendaQuery, Resultado<List<CitaAgendaResponse>>>
{
    public async Task<Resultado<List<CitaAgendaResponse>>> Handle(ConsultarAgendaQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var agenda = await citas.ListarAgendaAsync(conexion, query.ClaveUsuario, query.Fecha, cancellationToken);
        return Resultado<List<CitaAgendaResponse>>.Exito(agenda.ConvertAll(cita => new CitaAgendaResponse
        {
            Clave = cita.Clave,
            HoraInicio = cita.HoraInicio,
            HoraFin = cita.HoraFin,
            NombrePaciente = cita.NombrePaciente,
            ClavePaciente = cita.ClavePaciente,
            Consultorio = new ConsultorioResponse(cita.ClaveConsultorio, cita.NombreConsultorio),
            Estado = cita.Estado,
            LlegadaEn = cita.LlegadaEn,
            ClaveConsulta = cita.ClaveConsulta,
            TipoConsulta = cita.TipoConsulta,
        }));
    }
}
