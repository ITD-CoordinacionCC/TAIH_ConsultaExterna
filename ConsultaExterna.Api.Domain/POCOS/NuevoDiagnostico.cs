using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Diagnóstico que captura el médico (CU-10).</summary>
public sealed record NuevoDiagnostico(string CodigoCie10, TipoDiagnostico Tipo, CertezaDiagnostico Certeza, string? Observaciones);
