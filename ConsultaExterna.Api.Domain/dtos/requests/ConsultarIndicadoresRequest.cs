using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Filtros del query string de los indicadores de oportunidad (CU-21).</summary>
public sealed class ConsultarIndicadoresRequest
{
    [Display(Name = "desde")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public DateOnly? Desde { get; init; }

    [Display(Name = "hasta")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public DateOnly? Hasta { get; init; }

    /// <summary>Opcional: solo los indicadores de esta especialidad.</summary>
    public Guid? ClaveEspecialidad { get; init; }
}
