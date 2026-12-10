using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Nota de evolución por registrar: la evolución, la respuesta al tratamiento y su ajuste.</summary>
public sealed class RegistrarNotaEvolucionRequest
{
    public const string Mejoria = "MEJORIA";
    public const string SinCambios = "SIN_CAMBIOS";
    public const string Empeoramiento = "EMPEORAMIENTO";

    [Display(Name = "evolucion")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.TextoClinico, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Evolucion { get; init; }

    /// <summary>Texto y no enum, para que un valor inválido responda con el mensaje común.</summary>
    [Display(Name = "respuestaTratamiento")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(Mejoria, SinCambios, Empeoramiento, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? RespuestaTratamiento { get; init; }

    [Display(Name = "ajusteTratamiento")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.TextoClinico, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? AjusteTratamiento { get; init; }

    /// <summary><c>SIN_CAMBIOS</c> → <see cref="Enums.RespuestaTratamiento.SinCambios"/>; los textos sin espacios a los lados.</summary>
    public NuevaNotaEvolucion ANota() => new(
        Evolucion!.Trim(),
        Enum.Parse<RespuestaTratamiento>(RespuestaTratamiento!.Replace("_", string.Empty), ignoreCase: true),
        AjusteTratamiento!.Trim());
}
