namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/horarios</c>.</summary>
public sealed class ProgramarHorarioModel
{
    public Guid ClaveMedico { get; init; }

    public Guid ClaveConsultorio { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public int DuracionMinutos { get; init; }
}
