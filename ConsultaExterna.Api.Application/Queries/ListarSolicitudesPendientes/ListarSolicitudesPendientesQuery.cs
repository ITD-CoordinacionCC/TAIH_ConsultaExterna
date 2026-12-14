using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarSolicitudesPendientes;

/// <summary>REC-003: las solicitudes de cita que recepción tiene por agendar.</summary>
public sealed record ListarSolicitudesPendientesQuery : IRequest<Resultado<List<SolicitudPendienteResponse>>>;
