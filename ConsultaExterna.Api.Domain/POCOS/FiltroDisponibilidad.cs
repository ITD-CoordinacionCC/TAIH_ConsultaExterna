namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Espacios libres de una especialidad en una fecha, opcionalmente de un médico, posteriores a <c>Ahora</c>.</summary>
public sealed record FiltroDisponibilidad(Guid ClaveEspecialidad, DateOnly Fecha, Guid? ClaveMedico, DateTime Ahora);
