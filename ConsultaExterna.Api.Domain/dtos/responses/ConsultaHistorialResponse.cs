using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Consulta del historial del paciente: cuándo empezó (UTC), su médico, su estado, sus diagnósticos, su receta y sus estudios.</summary>
public sealed record ConsultaHistorialResponse(
    Guid Clave,
    DateTimeOffset InicioEn,
    string NombreMedico,
    EstadoConsulta Estado,
    List<DiagnosticoHistorialResponse> Diagnosticos,
    RecetaResumenResponse? Receta)
{
    /// <summary>Los estudios solicitados (CU-14), con su clave para consultar su resultado (CU-15).</summary>
    public List<EstudioSolicitadoResponse> EstudiosSolicitados { get; init; } = [];
}

/// <summary>Diagnóstico de una consulta del historial.</summary>
public sealed record DiagnosticoHistorialResponse(string CodigoCie10, string Descripcion, TipoDiagnostico Tipo);
