using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Filtros del query string para consultar los espacios libres.</summary>
public sealed class ConsultarDisponibilidadRequest
{
    [Display(Name = "claveEspecialidad")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClaveEspecialidad { get; init; }

    [Display(Name = "fecha")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public DateOnly? Fecha { get; init; }

    /// <summary>Opcional: solo los espacios de este médico.</summary>
    public Guid? ClaveMedico { get; init; }
}
