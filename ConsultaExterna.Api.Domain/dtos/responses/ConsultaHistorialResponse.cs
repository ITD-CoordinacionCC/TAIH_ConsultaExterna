using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Consulta del historial del paciente: cuándo empezó (UTC), su médico, su estado y sus diagnósticos.</summary>
public sealed record ConsultaHistorialResponse(
    Guid Clave,
    DateTimeOffset InicioEn,
    string NombreMedico,
    EstadoConsulta Estado,
    List<DiagnosticoHistorialResponse> Diagnosticos);

/// <summary>Diagnóstico de una consulta del historial.</summary>
public sealed record DiagnosticoHistorialResponse(string CodigoCie10, string Descripcion, TipoDiagnostico Tipo);
