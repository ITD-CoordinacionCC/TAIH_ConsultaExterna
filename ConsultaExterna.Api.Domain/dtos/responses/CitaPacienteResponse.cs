using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Cita de un paciente para otros módulos (REC-001): cuándo es, de qué especialidad, su estado y si el
/// paciente asistió, es decir, si se registró su llegada.
/// </summary>
public sealed record CitaPacienteResponse(
    Guid Clave,
    DateOnly Fecha,
    TimeOnly HoraInicio,
    string Especialidad,
    EstadoCita Estado,
    bool Asistio);
