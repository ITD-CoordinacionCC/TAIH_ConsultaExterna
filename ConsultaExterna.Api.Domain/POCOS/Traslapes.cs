namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Indica si el médico o el consultorio ya tienen un horario que se cruza con otro.</summary>
public sealed record Traslapes(bool Medico, bool Consultorio);
