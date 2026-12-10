using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Fecha de la agenda que consulta el médico autenticado.</summary>
public sealed class ConsultarAgendaRequest
{
    [Display(Name = "fecha")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public DateOnly? Fecha { get; init; }
}
