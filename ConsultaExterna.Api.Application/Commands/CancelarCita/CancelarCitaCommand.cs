using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.CancelarCita;

/// <summary>CU-06: cancela una cita agendada y libera su espacio.</summary>
public sealed record CancelarCitaCommand(Guid ClaveCita, string Motivo) : IRequest<Resultado<CitaCanceladaResponse>>;
