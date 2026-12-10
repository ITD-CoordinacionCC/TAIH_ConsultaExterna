namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Horario programado y la cantidad de espacios que se generaron.</summary>
public sealed class HorarioAtencionResponse
{
    public Guid Clave { get; init; }

    public required MedicoResponse Medico { get; init; }

    public required ConsultorioResponse Consultorio { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public int DuracionMinutos { get; init; }

    public int EspaciosGenerados { get; init; }
}
