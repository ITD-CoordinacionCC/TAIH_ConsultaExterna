using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RecibirSolicitudCita;

/// <summary>REC-003: otro módulo pide una cita para un paciente; recepción la agenda después.</summary>
public sealed record RecibirSolicitudCitaCommand(NuevaSolicitudCita Solicitud) : IRequest<Resultado<SolicitudCitaResponse>>;
