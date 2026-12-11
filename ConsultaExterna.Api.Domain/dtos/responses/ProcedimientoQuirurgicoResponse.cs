namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Procedimiento del catálogo de Quirófano (ENV-008), para elegirlo al referir a Quirófano.</summary>
public sealed record ProcedimientoQuirurgicoResponse(string ClaveProcedimiento, string Nombre);
