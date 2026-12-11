namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Hoja de indicaciones de una consulta cerrada (CU-20), para el paciente y su familia: quién lo
/// atendió y cuándo (UTC), sus diagnósticos, el plan de manejo, la receta, los estudios y la fecha sugerida de seguimiento.
/// </summary>
public sealed record HojaIndicacionesResponse(
    Guid Clave,
    string NombrePaciente,
    string NombreMedico,
    string Especialidad,
    DateTimeOffset InicioEn,
    List<DiagnosticoHistorialResponse> Diagnosticos,
    string PlanManejo,
    DateOnly? FechaSeguimiento)
{
    /// <summary>La receta con sus folios y su estado en Farmacia (CU-17); nula si la consulta no tiene.</summary>
    public RecetaResumenResponse? Receta { get; init; }

    /// <summary>Los estudios solicitados (CU-14), en el orden en que se solicitaron.</summary>
    public List<EstudioSolicitadoResponse> EstudiosSolicitados { get; init; } = [];

    /// <summary>Las referencias a otros servicios (CU-18), en el orden en que se emitieron.</summary>
    public List<ReferenciaHojaResponse> Referencias { get; init; } = [];
}
