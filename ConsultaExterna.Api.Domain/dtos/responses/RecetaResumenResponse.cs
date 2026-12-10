using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>La receta de una consulta en el historial y en la hoja de indicaciones: sus folios y su estado en Farmacia.</summary>
public sealed record RecetaResumenResponse(string Folio, string FolioFarmacia, EstadoReceta Estado);
