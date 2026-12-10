using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Cita cancelada: su estado, el motivo y el momento de la cancelación en UTC.</summary>
public sealed record CitaCanceladaResponse(Guid Clave, EstadoCita Estado, string Motivo, DateTime CanceladaEn);
