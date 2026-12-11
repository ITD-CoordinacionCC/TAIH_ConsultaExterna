using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Referencia de una consulta como se lee de la base (CU-18), para su hoja de indicaciones.</summary>
public sealed class ReferenciaLeida
{
    public ServicioDestino ServicioDestino { get; init; }

    public string Motivo { get; init; } = string.Empty;

    public PrioridadReferencia Prioridad { get; init; }

    public string FolioDestino { get; init; } = string.Empty;

    public ReferenciaHojaResponse AReferencia() => new(ServicioDestino, Motivo, Prioridad, FolioDestino);
}
