using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Acción preventiva por registrar en la consulta: el tipo, la descripción y, en la detección, el resultado.</summary>
public sealed class RegistrarAccionPreventivaRequest : IValidatableObject
{
    public const string Orientacion = "ORIENTACION";
    public const string Vacunacion = "VACUNACION";
    public const string Deteccion = "DETECCION";

    /// <summary>Texto y no enum, para que un valor inválido responda con el mensaje común.</summary>
    [Display(Name = "tipo")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(Orientacion, Vacunacion, Deteccion, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? Tipo { get; init; }

    [Display(Name = "descripcion")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.DescripcionAccionPreventiva, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Descripcion { get; init; }

    [Display(Name = "resultado")]
    [MaxLength(Longitudes.ResultadoAccionPreventiva, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Resultado { get; init; }

    /// <summary>Se revisa solo con los campos válidos: la detección requiere un resultado.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EsDeteccion && string.IsNullOrWhiteSpace(Resultado))
        {
            yield return new ValidationResult(MensajesError.DeteccionSinResultado, [nameof(Resultado)]);
        }
    }

    /// <summary>Los textos sin espacios a los lados; fuera de la detección el resultado no se guarda.</summary>
    public NuevaAccionPreventiva AAccion() => new(
        Enum.Parse<TipoAccionPreventiva>(Tipo!, ignoreCase: true),
        Descripcion!.Trim(),
        EsDeteccion ? Resultado!.Trim() : null);

    private bool EsDeteccion => Tipo == Deteccion;
}
