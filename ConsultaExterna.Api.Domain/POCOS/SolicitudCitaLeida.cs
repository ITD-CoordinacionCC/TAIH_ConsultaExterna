namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Solicitud de cita con la fecha y la hora de su cita, si tiene una que no se canceló.</summary>
public sealed class SolicitudCitaLeida
{
    public string Folio { get; init; } = string.Empty;

    /// <summary>Fecha y hora locales de la cita, sin zona; nula si no tiene o si se canceló.</summary>
    public DateTime? FechaCita { get; init; }
}
