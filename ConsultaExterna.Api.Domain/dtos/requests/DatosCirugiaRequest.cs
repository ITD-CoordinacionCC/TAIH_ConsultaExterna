using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>
/// Lo que Quirófano necesita para la solicitud de cirugía (ENV-008): el procedimiento de su catálogo,
/// el tipo de cirugía y si requiere sangre, con su componente y sus unidades.
/// </summary>
public sealed class DatosCirugiaRequest : IValidatableObject
{
    public const string Electiva = "ELECTIVA";
    public const string Urgente = "URGENTE";
    public const string Emergencia = "EMERGENCIA";
    public const string Eritrocitos = "ERITROCITOS";
    public const string PlasmaFrescoCongelado = "PLASMA_FRESCO_CONGELADO";
    public const string Plaquetas = "PLAQUETAS";
    public const string Crioprecipitado = "CRIOPRECIPITADO";
    public const int UnidadesMaximas = 20;

    [Display(Name = "claveProcedimiento")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.ClaveProcedimiento, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? ClaveProcedimiento { get; init; }

    [Display(Name = "tipoCirugia")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(null, Electiva, Urgente, Emergencia, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? TipoCirugia { get; init; }

    [Display(Name = "requiereSangre")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public bool? RequiereSangre { get; init; }

    [Display(Name = "componenteSangre")]
    [AllowedValues(null, Eritrocitos, PlasmaFrescoCongelado, Plaquetas, Crioprecipitado, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? ComponenteSangre { get; init; }

    [Display(Name = "unidadesSangre")]
    [Range(1, UnidadesMaximas, ErrorMessage = MensajesError.Rango)]
    public int? UnidadesSangre { get; init; }

    /// <summary>Con sangre van el componente y las unidades.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (RequiereSangre == true && (ComponenteSangre is null || UnidadesSangre is null))
        {
            yield return new ValidationResult(MensajesError.SangreIncompleta, [nameof(ComponenteSangre)]);
        }
    }

    /// <summary>Los datos ya validados; sin sangre, el componente y las unidades no viajan.</summary>
    public DatosCirugia ADatos() => RequiereSangre!.Value
        ? new DatosCirugia(ClaveProcedimiento!.Trim(), Convertir<TipoCirugia>(TipoCirugia!), true, Convertir<Enums.ComponenteSangre>(ComponenteSangre!), UnidadesSangre)
        : new DatosCirugia(ClaveProcedimiento!.Trim(), Convertir<TipoCirugia>(TipoCirugia!), false, null, null);

    private static T Convertir<T>(string valor) where T : struct, Enum =>
        Enum.Parse<T>(valor.Replace("_", string.Empty, StringComparison.Ordinal), ignoreCase: true);
}
