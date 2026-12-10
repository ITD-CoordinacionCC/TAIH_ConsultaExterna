namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Espacio cuya disponibilidad cambió; viaja en el mensaje <c>DisponibilidadAgendaCambiada</c>.</summary>
public sealed class DisponibilidadEspacioResponse
{
    public Guid ClaveEspacio { get; init; }

    public Guid ClaveMedico { get; init; }

    public Guid ClaveConsultorio { get; init; }

    public string Especialidad { get; init; } = string.Empty;

    public DateOnly Fecha { get; init; }

    public TimeOnly Hora { get; init; }

    public bool Libre { get; init; }
}
