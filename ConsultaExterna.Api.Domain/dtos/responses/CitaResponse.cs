namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Cita agendada: su clave, cuándo es y con qué médico y en qué consultorio.</summary>
public sealed class CitaResponse
{
    public Guid Clave { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public required MedicoResponse Medico { get; init; }

    public required ConsultorioResponse Consultorio { get; init; }
}
