using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Diagnóstico por registrar en la consulta: el código CIE-10, el tipo, la certeza y las observaciones.</summary>
public sealed class RegistrarDiagnosticoRequest
{
    public const string Principal = "PRINCIPAL";
    public const string Secundario = "SECUNDARIO";
    public const string Presuntivo = "PRESUNTIVO";
    public const string Definitivo = "DEFINITIVO";

    [Display(Name = "codigoCie10")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.CodigoCie10, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? CodigoCie10 { get; init; }

    /// <summary>Texto y no enum, para que un valor inválido responda con el mensaje común.</summary>
    [Display(Name = "tipo")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(Principal, Secundario, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? Tipo { get; init; }

    [Display(Name = "certeza")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(Presuntivo, Definitivo, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? Certeza { get; init; }

    [Display(Name = "observaciones")]
    [MaxLength(Longitudes.ObservacionesDiagnostico, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Observaciones { get; init; }

    /// <summary>El código en mayúsculas y sin espacios a los lados; las observaciones en blanco quedan nulas.</summary>
    public NuevoDiagnostico ADiagnostico() => new(
        CodigoCie10!.Trim().ToUpperInvariant(),
        Enum.Parse<TipoDiagnostico>(Tipo!, ignoreCase: true),
        Enum.Parse<CertezaDiagnostico>(Certeza!, ignoreCase: true),
        string.IsNullOrWhiteSpace(Observaciones) ? null : Observaciones.Trim());
}
