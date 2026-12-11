using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Lo que Imagenología informa de un estudio (ENV-007): su estado, sus fechas en UTC y su informe, nulo mientras no esté interpretado.</summary>
public sealed record ResultadoImagenologia(
    EstadoEstudio Estado,
    DateTimeOffset? FechaProgramada,
    DateTimeOffset? FechaRealizacion,
    InformeEstudio? Informe);

/// <summary>Informe del radiólogo: hallazgos, conclusión y cuándo se interpretó (UTC). Imagenología no informa quién lo interpretó.</summary>
public sealed record InformeEstudio(
    string Hallazgos,
    string Conclusion,
    DateTimeOffset FechaInterpretacion);
