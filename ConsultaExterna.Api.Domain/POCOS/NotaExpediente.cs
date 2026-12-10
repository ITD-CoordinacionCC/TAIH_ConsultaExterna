namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Nota de la consulta que se envía a Expediente Clínico (ENV-003): sus datos, el plan de manejo y
/// el inicio y el cierre en el reloj local del hospital, porque el contrato pide fechas sin zona.
/// </summary>
public sealed record NotaExpediente(NotaConsulta Consulta, string PlanManejo, DateTime InicioLocal, DateTime CierreLocal);
