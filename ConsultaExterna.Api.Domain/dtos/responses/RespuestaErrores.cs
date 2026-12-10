namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Respuesta de error: <c>{ "errors": [ "..." ] }</c>.</summary>
public sealed record RespuestaErrores(List<string> Errors);
