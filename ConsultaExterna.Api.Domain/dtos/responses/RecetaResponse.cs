using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Receta emitida: su folio de Consulta Externa y el folio y el estado que le dio Farmacia.</summary>
public sealed record RecetaResponse(Guid Clave, Guid ClaveConsulta, string Folio, string FolioFarmacia, EstadoReceta Estado);
