using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarSolicitudCita;

/// <summary>REC-003: el módulo que mandó la solicitud consulta si ya tiene cita y cuándo es.</summary>
public sealed record ConsultarSolicitudCitaQuery(string Folio) : IRequest<Resultado<SolicitudCitaResponse>>;
