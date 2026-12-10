namespace ConsultaExterna.Api.Domain.Enums;

/// <summary>Estado de una cita; se guarda con su nombre (<c>Agendada</c>).</summary>
public enum EstadoCita
{
    Agendada,
    EnEspera,
    EnConsulta,
    Atendida,
    Cancelada
}
