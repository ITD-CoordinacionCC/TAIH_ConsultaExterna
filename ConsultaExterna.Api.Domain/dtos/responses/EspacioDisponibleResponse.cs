namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Espacio libre que puede ofrecerse como cita.</summary>
public sealed class EspacioDisponibleResponse
{
    public Guid Clave { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public required MedicoResponse Medico { get; init; }

    public required ConsultorioResponse Consultorio { get; init; }
}
