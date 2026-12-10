namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Cita con la fecha de su espacio, para revisar si es de hoy.</summary>
public sealed class CitaConFecha
{
    public long Id { get; init; }

    public Guid Clave { get; init; }

    /// <summary>Nombre de un <see cref="Enums.EstadoCita"/>.</summary>
    public string Estado { get; init; } = string.Empty;

    public DateOnly Fecha { get; init; }
}
