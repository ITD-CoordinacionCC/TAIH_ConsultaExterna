using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Paciente de Trabajo Social cuyas citas agendadas se buscan.</summary>
public sealed class ListarCitasPacienteRequest
{
    [Display(Name = "clavePaciente")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClavePaciente { get; init; }
}
