namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta exitosa de la API: <c>{ "data": { "type", "attributes" } }</c>.</summary>
public sealed record RespuestaApi<T>(RecursoApi<T> Data);

public sealed record RecursoApi<T>(string Type, T Attributes);

/// <summary>Respuesta de error de la API: <c>{ "errors": [ "..." ] }</c>.</summary>
public sealed record RespuestaErroresApi(List<string> Errors);

/// <summary>Respuesta exitosa con una lista: <c>{ "data": [ { "type", "attributes" } ] }</c>.</summary>
public sealed record RespuestaListaApi<T>(List<RecursoApi<T>> Data);
