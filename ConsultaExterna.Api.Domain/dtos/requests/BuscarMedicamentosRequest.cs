using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Texto con que el médico busca un medicamento por su nombre genérico.</summary>
public sealed class BuscarMedicamentosRequest
{
    public const int LongitudMinimaBusqueda = 3;

    [Display(Name = "busqueda")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MinLength(LongitudMinimaBusqueda, ErrorMessage = MensajesError.LongitudMinima)]
    public string? Busqueda { get; init; }
}
