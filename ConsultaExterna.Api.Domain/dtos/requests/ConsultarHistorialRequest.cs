using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Página del historial de consultas del paciente; empieza en 1.</summary>
public sealed class ConsultarHistorialRequest
{
    [Display(Name = "pagina")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.PaginaMinima, int.MaxValue, ErrorMessage = MensajesError.PaginaInvalida)]
    public int? Pagina { get; init; }
}
