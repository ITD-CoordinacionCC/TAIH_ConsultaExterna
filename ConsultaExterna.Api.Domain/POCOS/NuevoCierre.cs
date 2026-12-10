namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Lo que captura el médico al cerrar la consulta (CU-19): el plan de manejo y, si la sugiere, la fecha de seguimiento.</summary>
public sealed record NuevoCierre(string PlanManejo, DateOnly? FechaSeguimiento);
