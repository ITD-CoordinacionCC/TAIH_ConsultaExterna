namespace ConsultaExterna.Api.Domain.Enums;

/// <summary>
/// Estado de una solicitud de cita (REC-003). No se guarda: está <c>Programada</c> mientras tiene una
/// cita que no se canceló.
/// </summary>
public enum EstadoSolicitudCita
{
    Solicitada,
    Programada
}
