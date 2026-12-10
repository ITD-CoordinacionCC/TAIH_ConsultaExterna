using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Cierre de la consulta: el plan de manejo y, si el médico la sugiere, la fecha de la cita de seguimiento.</summary>
public sealed class CerrarConsultaRequest
{
    /// <summary>Indicaciones y recomendaciones no farmacológicas.</summary>
    [Display(Name = "planManejo")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.TextoClinico, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? PlanManejo { get; init; }

    [Display(Name = "fechaSeguimiento")]
    public DateOnly? FechaSeguimiento { get; init; }

    /// <summary>El plan sin espacios a los lados.</summary>
    public NuevoCierre ACierre() => new(PlanManejo!.Trim(), FechaSeguimiento);
}
