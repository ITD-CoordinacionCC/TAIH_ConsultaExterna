using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Resultado de un estudio (CU-15): los datos de la solicitud guardados aquí, y el estado, las fechas
/// (UTC) y el informe que da Imagenología; el informe es nulo mientras no esté interpretado.
/// </summary>
public sealed record ResultadoEstudioResponse(
    Guid Clave,
    TipoEstudio TipoEstudio,
    string RegionAnatomica,
    PrioridadEstudio Prioridad,
    string FolioImagenologia,
    EstadoEstudio Estado,
    DateTimeOffset? FechaProgramada,
    DateTimeOffset? FechaRealizacion,
    InformeEstudio? Informe);
