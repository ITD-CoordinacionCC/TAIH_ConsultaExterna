using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Columnas de la receta que se leen junto con su consulta; nulas si la consulta no tiene receta.</summary>
public abstract class ConRecetaLeida
{
    public string? RecetaFolio { get; init; }

    public string? RecetaFolioFarmacia { get; init; }

    public EstadoReceta? RecetaEstado { get; init; }

    /// <summary>El resumen de la receta, o nulo si la consulta no tiene.</summary>
    public RecetaResumenResponse? AReceta() =>
        RecetaFolio is null ? null : new RecetaResumenResponse(RecetaFolio, RecetaFolioFarmacia!, RecetaEstado!.Value);
}
