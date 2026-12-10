using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Paciente de Trabajo Social cuyas citas agendadas se buscan; con <c>soloHoy</c>, solo las de hoy.</summary>
public sealed class ListarCitasPacienteRequest
{
    [Display(Name = "clavePaciente")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClavePaciente { get; init; }

    [Display(Name = "soloHoy")]
    public bool SoloHoy { get; init; }
}
