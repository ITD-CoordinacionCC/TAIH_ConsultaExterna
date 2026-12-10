namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Hoja de indicaciones de una consulta cerrada (CU-20), para el paciente y su familia: quién lo
/// atendió y cuándo (UTC), sus diagnósticos, el plan de manejo, la receta y la fecha sugerida de seguimiento.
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

    /// <summary>Los estudios solicitados; los agrega el CU-14, mientras tanto la lista está vacía.</summary>
    public List<object> EstudiosSolicitados { get; init; } = [];

    /// <summary>Las referencias a otros servicios; las agrega el CU-18, mientras tanto la lista está vacía.</summary>
    public List<object> Referencias { get; init; } = [];
}
