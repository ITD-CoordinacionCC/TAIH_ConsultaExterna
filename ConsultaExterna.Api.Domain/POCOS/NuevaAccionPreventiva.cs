using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Acción preventiva que captura el médico (CU-12); el resultado solo en la detección.</summary>
public sealed record NuevaAccionPreventiva(TipoAccionPreventiva Tipo, string Descripcion, string? Resultado);
