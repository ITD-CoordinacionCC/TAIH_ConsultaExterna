namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Llave interna y clave pública que la base asignó a un registro nuevo.</summary>
public sealed record Insertado(long Id, Guid Clave);
