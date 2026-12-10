using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Espacio libre al que se mueve la cita.</summary>
public sealed class ReprogramarCitaRequest
{
    [Display(Name = "claveEspacio")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClaveEspacio { get; init; }
}
