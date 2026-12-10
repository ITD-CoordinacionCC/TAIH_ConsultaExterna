namespace ConsultaExterna.Web.Models;

/// <summary>Cita que agendó la API.</summary>
public sealed class CitaModel
{
    public Guid Clave { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public required MedicoModel Medico { get; init; }

    public required ConsultorioModel Consultorio { get; init; }
}
