using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Nota de evolución registrada en una consulta.</summary>
public sealed record NotaEvolucionResponse(
    Guid Clave,
    Guid ClaveConsulta,
    string Evolucion,
    RespuestaTratamiento RespuestaTratamiento,
    string AjusteTratamiento);
