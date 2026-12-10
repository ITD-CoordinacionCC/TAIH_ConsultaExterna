using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Consulta cerrada: su estado, el folio del documento en Expediente Clínico y el momento del cierre en UTC.</summary>
public sealed record ConsultaCerradaResponse(Guid Clave, EstadoConsulta Estado, string FolioExpediente, DateTime CerradaEn);
