using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Cita cuyo paciente ya llegó: su clave, su estado y la hora de llegada en UTC.</summary>
public sealed record LlegadaCitaResponse(Guid Clave, EstadoCita Estado, DateTime LlegadaEn);
