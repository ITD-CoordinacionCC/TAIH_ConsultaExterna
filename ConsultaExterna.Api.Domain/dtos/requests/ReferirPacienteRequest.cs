using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Referencia a otro servicio: destino, motivo, código CIE-10 del diagnóstico de la consulta que la justifica y prioridad.</summary>
public sealed class ReferirPacienteRequest : IValidatableObject
{
    public const string Quirofano = "QUIROFANO";
    public const string PisoHospitalario = "PISO_HOSPITALARIO";
    public const string Urgencias = "URGENCIAS";
    public const string TrabajoSocial = "TRABAJO_SOCIAL";
    public const string Ordinaria = "ORDINARIA";
    public const string Preferente = "PREFERENTE";
    public const string Urgente = "URGENTE";

    /// <summary>
    /// Texto y no enum, para que un valor inválido responda con el mensaje común. Los catálogos admiten
    /// nulo para que un campo que falta solo responda que es obligatorio.
    /// </summary>
    [Display(Name = "servicioDestino")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(null, Quirofano, PisoHospitalario, Urgencias, TrabajoSocial, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? ServicioDestino { get; init; }

    [Display(Name = "motivo")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.MotivoReferencia, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Motivo { get; init; }

    [Display(Name = "codigoCie10")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.CodigoCie10, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? CodigoCie10 { get; init; }

    [Display(Name = "prioridad")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(null, Ordinaria, Preferente, Urgente, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? Prioridad { get; init; }

    /// <summary>Datos de la cirugía; obligatorios solo si el destino es Quirófano, y para los demás se ignoran.</summary>
    [Display(Name = "cirugia")]
    public DatosCirugiaRequest? Cirugia { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ServicioDestino == Quirofano && Cirugia is null)
        {
            yield return new ValidationResult(MensajesError.CirugiaRequerida, [nameof(Cirugia)]);
        }
    }

    /// <summary>La referencia ya validada, con el motivo y el código sin espacios a los lados.</summary>
    public NuevaReferencia AReferencia() => new(
        Enum.Parse<Enums.ServicioDestino>(ServicioDestino!.Replace("_", string.Empty, StringComparison.Ordinal), ignoreCase: true),
        Motivo!.Trim(),
        CodigoCie10!.Trim(),
        Enum.Parse<PrioridadReferencia>(Prioridad!, ignoreCase: true),
        ServicioDestino == Quirofano ? Cirugia!.ADatos() : null);
}
