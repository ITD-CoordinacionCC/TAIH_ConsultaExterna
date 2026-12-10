using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Valoración clínica con que empieza la consulta (CU-09).</summary>
public sealed record Valoracion(
    TipoConsulta Tipo,
    string MotivoConsulta,
    string PadecimientoActual,
    SignosVitales Signos,
    string ExploracionFisica);
