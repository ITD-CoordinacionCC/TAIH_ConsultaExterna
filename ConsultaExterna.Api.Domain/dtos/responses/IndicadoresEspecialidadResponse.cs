namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Indicadores de oportunidad de una especialidad en el rango (CU-21). Los promedios van redondeados a
/// un decimal y son nulos si no hay citas con qué calcularlos.
/// </summary>
/// <param name="EsperaPromedioMinutos">De la llegada del paciente al inicio de su consulta.</param>
/// <param name="DiasPromedioAgenda">De la fecha en que se agendó la cita (hora local) a la fecha de la cita.</param>
public sealed record IndicadoresEspecialidadResponse(
    Guid ClaveEspecialidad,
    string Especialidad,
    decimal? EsperaPromedioMinutos,
    decimal? DiasPromedioAgenda,
    int CitasAtendidas,
    int CitasCanceladas);
