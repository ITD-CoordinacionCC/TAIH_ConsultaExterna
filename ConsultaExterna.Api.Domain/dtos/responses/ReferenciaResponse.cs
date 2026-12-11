using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Referencia emitida: su clave, la de su consulta, su folio de Consulta Externa, el servicio destino y el folio que le dio.</summary>
public sealed record ReferenciaResponse(Guid Clave, Guid ClaveConsulta, string Folio, ServicioDestino ServicioDestino, string FolioDestino);

/// <summary>Referencia de una consulta, como se muestra en su hoja de indicaciones (CU-20).</summary>
public sealed record ReferenciaHojaResponse(ServicioDestino ServicioDestino, string Motivo, PrioridadReferencia Prioridad, string FolioDestino);
