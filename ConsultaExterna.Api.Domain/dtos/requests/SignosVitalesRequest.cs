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
    [Range(Limites.TensionSistolicaMinima, Limites.TensionSistolicaMaxima, ErrorMessage = MensajesError.Rango)]
    public short? TensionArterialSistolica { get; init; }

    [Display(Name = "tensionArterialDiastolica")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.TensionDiastolicaMinima, Limites.TensionDiastolicaMaxima, ErrorMessage = MensajesError.Rango)]
    public short? TensionArterialDiastolica { get; init; }

    [Display(Name = "frecuenciaCardiaca")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.FrecuenciaCardiacaMinima, Limites.FrecuenciaCardiacaMaxima, ErrorMessage = MensajesError.Rango)]
    public short? FrecuenciaCardiaca { get; init; }

    [Display(Name = "frecuenciaRespiratoria")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.FrecuenciaRespiratoriaMinima, Limites.FrecuenciaRespiratoriaMaxima, ErrorMessage = MensajesError.Rango)]
    public short? FrecuenciaRespiratoria { get; init; }

    [Display(Name = "temperatura")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(typeof(decimal), Limites.TemperaturaMinima, Limites.TemperaturaMaxima, ParseLimitsInInvariantCulture = true, ErrorMessage = MensajesError.Rango)]
    public decimal? Temperatura { get; init; }

    [Display(Name = "saturacionOxigeno")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.SaturacionOxigenoMinima, Limites.SaturacionOxigenoMaxima, ErrorMessage = MensajesError.Rango)]
    public short? SaturacionOxigeno { get; init; }

    [Display(Name = "pesoKg")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(typeof(decimal), Limites.PesoMinimoKg, Limites.PesoMaximoKg, ParseLimitsInInvariantCulture = true, ErrorMessage = MensajesError.Rango)]
    public decimal? PesoKg { get; init; }

    [Display(Name = "tallaCm")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.TallaMinimaCm, Limites.TallaMaximaCm, ErrorMessage = MensajesError.Rango)]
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
