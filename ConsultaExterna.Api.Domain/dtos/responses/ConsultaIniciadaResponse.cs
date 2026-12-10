using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Consulta recién abierta: su clave, la de su cita, su estado y su hora de inicio en UTC.</summary>
public sealed record ConsultaIniciadaResponse(Guid Clave, Guid ClaveCita, EstadoConsulta Estado, DateTime InicioEn);
