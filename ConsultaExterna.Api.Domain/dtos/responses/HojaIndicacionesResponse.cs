namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Hoja de indicaciones de una consulta cerrada (CU-20), para el paciente y su familia: quién lo
/// atendió y cuándo (UTC), sus diagnósticos, el plan de manejo y la fecha sugerida de seguimiento.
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
    /// <summary>La receta con su folio y su estado en Farmacia; la agrega el CU-17, mientras tanto es nula.</summary>
    public object? Receta { get; init; }

    /// <summary>Los estudios solicitados; los agrega el CU-14, mientras tanto la lista está vacía.</summary>
    public List<object> EstudiosSolicitados { get; init; } = [];

    /// <summary>Las referencias a otros servicios; las agrega el CU-18, mientras tanto la lista está vacía.</summary>
    public List<object> Referencias { get; init; } = [];
}
