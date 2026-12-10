using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.ProgramarHorario;

/// <summary>CU-01: horario de atención de un médico en un consultorio, en el reloj local del hospital.</summary>
public sealed class ProgramarHorarioCommand : IRequest<Resultado<HorarioAtencionResponse>>
{
    public Guid ClaveMedico { get; init; }

    public Guid ClaveConsultorio { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public int DuracionMinutos { get; init; }
}
