namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Médico con su nombre de usuario y el nombre de su especialidad.</summary>
public sealed record MedicoDetalle(long Id, Guid Clave, string Nombre, string Especialidad);
