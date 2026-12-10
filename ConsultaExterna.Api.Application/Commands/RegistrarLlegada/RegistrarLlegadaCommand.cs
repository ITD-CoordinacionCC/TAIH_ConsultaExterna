using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RegistrarLlegada;

/// <summary>CU-07: registra que el paciente llegó a su cita de hoy y la deja en espera.</summary>
public sealed record RegistrarLlegadaCommand(Guid ClaveCita) : IRequest<Resultado<LlegadaCitaResponse>>;
