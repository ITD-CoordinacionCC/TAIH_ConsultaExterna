using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Cita por agendar: el paciente de Trabajo Social, el espacio libre y el motivo.</summary>
public sealed class AgendarCitaRequest
{
    [Display(Name = "clavePaciente")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClavePaciente { get; init; }

    [Display(Name = "claveEspacio")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClaveEspacio { get; init; }

    [Display(Name = "motivo")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.MotivoCita, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Motivo { get; init; }
}
