using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Estudio solicitado en una consulta, con su clave para consultar su resultado y el folio que le dio Imagenología.</summary>
public sealed record EstudioSolicitadoResponse(
    Guid Clave,
    TipoEstudio TipoEstudio,
    string RegionAnatomica,
    PrioridadEstudio Prioridad,
    string FolioImagenologia);
