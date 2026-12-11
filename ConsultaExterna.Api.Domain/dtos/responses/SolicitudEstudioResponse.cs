namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Estudio solicitado: su clave, la de su consulta y el folio que le dio Imagenología.</summary>
public sealed record SolicitudEstudioResponse(Guid Clave, Guid ClaveConsulta, string FolioImagenologia);
