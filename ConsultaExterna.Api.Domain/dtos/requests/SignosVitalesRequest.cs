using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>
/// Signos vitales de la valoración. Los rangos son límites de captura, para rechazar errores de
/// dedo, no valores normales.
/// </summary>
public sealed class SignosVitalesRequest : IValidatableObject
{
    [Display(Name = "tensionArterialSistolica")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(50, 260, ErrorMessage = MensajesError.Rango)]
    public short? TensionArterialSistolica { get; init; }

    [Display(Name = "tensionArterialDiastolica")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(30, 160, ErrorMessage = MensajesError.Rango)]
    public short? TensionArterialDiastolica { get; init; }

    [Display(Name = "frecuenciaCardiaca")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(20, 250, ErrorMessage = MensajesError.Rango)]
    public short? FrecuenciaCardiaca { get; init; }

    [Display(Name = "frecuenciaRespiratoria")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(5, 60, ErrorMessage = MensajesError.Rango)]
    public short? FrecuenciaRespiratoria { get; init; }

    [Display(Name = "temperatura")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(typeof(decimal), "30.0", "45.0", ParseLimitsInInvariantCulture = true, ErrorMessage = MensajesError.Rango)]
    public decimal? Temperatura { get; init; }

    [Display(Name = "saturacionOxigeno")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(50, 100, ErrorMessage = MensajesError.Rango)]
    public short? SaturacionOxigeno { get; init; }

    [Display(Name = "pesoKg")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(typeof(decimal), "0.5", "350", ParseLimitsInInvariantCulture = true, ErrorMessage = MensajesError.Rango)]
    public decimal? PesoKg { get; init; }

    [Display(Name = "tallaCm")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(30, 250, ErrorMessage = MensajesError.Rango)]
    public short? TallaCm { get; init; }

    /// <summary>Solo corre si cada campo pasó su validación, así que los valores no son nulos.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TensionArterialDiastolica!.Value >= TensionArterialSistolica!.Value)
        {
            yield return new ValidationResult(MensajesError.DiastolicaNoMenor, [nameof(TensionArterialDiastolica)]);
        }
    }

    public SignosVitales ASignos() => new(
        TensionArterialSistolica!.Value,
        TensionArterialDiastolica!.Value,
        FrecuenciaCardiaca!.Value,
        FrecuenciaRespiratoria!.Value,
        Temperatura!.Value,
        SaturacionOxigeno!.Value,
        PesoKg!.Value,
        TallaCm!.Value);
}
