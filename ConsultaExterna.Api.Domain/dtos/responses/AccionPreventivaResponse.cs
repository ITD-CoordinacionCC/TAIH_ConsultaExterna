using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Acción preventiva registrada en una consulta; el resultado es nulo fuera de la detección.</summary>
public sealed record AccionPreventivaResponse(
    Guid Clave,
    Guid ClaveConsulta,
    TipoAccionPreventiva Tipo,
    string Descripcion,
    string? Resultado);
