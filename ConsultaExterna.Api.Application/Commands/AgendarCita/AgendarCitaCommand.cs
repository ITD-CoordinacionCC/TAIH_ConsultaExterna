using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.AgendarCita;

/// <summary>
/// CU-04: reserva un espacio libre para un paciente con vigencia de derechos. Si atiende una solicitud
/// de cita de otro módulo (REC-003), la deja ligada a la cita.
/// </summary>
public sealed record AgendarCitaCommand(Guid ClavePaciente, Guid ClaveEspacio, string Motivo, Guid? ClaveSolicitud = null)
    : IRequest<Resultado<CitaResponse>>;
