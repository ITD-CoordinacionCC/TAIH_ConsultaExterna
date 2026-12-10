using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Horario de atención por programar; la fecha y las horas son del reloj local del hospital.</summary>
public sealed class ProgramarHorarioRequest
{
    [Display(Name = "claveMedico")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClaveMedico { get; init; }

    [Display(Name = "claveConsultorio")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClaveConsultorio { get; init; }

    [Display(Name = "fecha")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public DateOnly? Fecha { get; init; }

    [Display(Name = "horaInicio")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public TimeOnly? HoraInicio { get; init; }

    [Display(Name = "horaFin")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public TimeOnly? HoraFin { get; init; }

    [Display(Name = "duracionMinutos")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.DuracionMinimaMinutos, Limites.DuracionMaximaMinutos, ErrorMessage = MensajesError.Rango)]
    public int? DuracionMinutos { get; init; }
}
