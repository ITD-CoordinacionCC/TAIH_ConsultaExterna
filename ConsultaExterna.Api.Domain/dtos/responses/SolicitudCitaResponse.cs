using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Solicitud de cita para el módulo que la mandó (REC-003): su folio, su estado y, si ya está
/// programada, la fecha y la hora locales de la cita, sin zona.
/// </summary>
public sealed record SolicitudCitaResponse(string FolioSolicitud, EstadoSolicitudCita Estado, DateTime? FechaCita);
