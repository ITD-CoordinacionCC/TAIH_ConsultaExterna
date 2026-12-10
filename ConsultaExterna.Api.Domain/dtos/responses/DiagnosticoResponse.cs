using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Diagnóstico registrado en una consulta.</summary>
public sealed record DiagnosticoResponse(
    Guid Clave,
    Guid ClaveConsulta,
    string CodigoCie10,
    string Descripcion,
    TipoDiagnostico Tipo,
    CertezaDiagnostico Certeza,
    string? Observaciones);
