using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Nota de evolución que captura el médico (CU-11).</summary>
public sealed record NuevaNotaEvolucion(string Evolucion, RespuestaTratamiento RespuestaTratamiento, string AjusteTratamiento);
