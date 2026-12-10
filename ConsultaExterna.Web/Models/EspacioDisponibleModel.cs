namespace ConsultaExterna.Web.Models;

/// <summary>Espacio libre que regresa la API para ofrecerlo como cita.</summary>
public sealed class EspacioDisponibleModel
{
    public Guid Clave { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public required MedicoModel Medico { get; init; }

    public required ConsultorioModel Consultorio { get; init; }
}
