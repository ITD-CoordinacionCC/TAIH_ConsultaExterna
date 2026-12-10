namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Código del catálogo CIE-10 reducido; el código es su identificador.</summary>
public sealed record Cie10Response(string Codigo, string Descripcion);
