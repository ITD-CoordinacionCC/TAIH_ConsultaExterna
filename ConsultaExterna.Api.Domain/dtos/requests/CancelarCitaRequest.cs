using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Motivo por el que se cancela la cita.</summary>
public sealed class CancelarCitaRequest
{
    [Display(Name = "motivo")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.MotivoCancelacion, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Motivo { get; init; }

    /// <summary>El motivo sin espacios a los lados; solo se llama con la entrada válida.</summary>
    public string AMotivo() => Motivo!.Trim();
}
