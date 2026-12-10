namespace ConsultaExterna.Web.Models;

/// <summary>Horario que programó la API y la cantidad de espacios que generó.</summary>
public sealed class HorarioModel
{
    public required MedicoModel Medico { get; init; }

    public required ConsultorioModel Consultorio { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public int DuracionMinutos { get; init; }

    public int EspaciosGenerados { get; init; }
}
