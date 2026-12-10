using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>CURP del paciente que se busca, en el query string.</summary>
public sealed class BuscarPacienteRequest
{
    [Display(Name = "curp")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [RegularExpression(Patrones.Curp, ErrorMessage = MensajesError.CurpInvalida)]
    public string? Curp { get; init; }
}
