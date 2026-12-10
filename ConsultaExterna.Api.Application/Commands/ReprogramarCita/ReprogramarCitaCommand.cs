using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.ReprogramarCita;

/// <summary>CU-05: mueve una cita agendada a otro espacio libre.</summary>
public sealed record ReprogramarCitaCommand(Guid ClaveCita, Guid ClaveEspacio) : IRequest<Resultado<CitaResponse>>;
