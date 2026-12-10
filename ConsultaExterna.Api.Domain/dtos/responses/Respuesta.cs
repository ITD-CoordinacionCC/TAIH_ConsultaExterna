namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Respuesta exitosa: <c>{ "data": { "type", "attributes" } }</c>.</summary>
public sealed record Respuesta<T>(Recurso<T> Data);

public sealed record Recurso<T>(string Type, T Attributes);
