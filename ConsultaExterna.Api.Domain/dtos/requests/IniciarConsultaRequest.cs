using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Cita en espera que se atiende y la valoración inicial con que empieza su consulta.</summary>
public sealed class IniciarConsultaRequest
{
    public const string PrimeraVez = "PRIMERA_VEZ";
    public const string Subsecuente = "SUBSECUENTE";

    [Display(Name = "claveCita")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? ClaveCita { get; init; }

    /// <summary>Texto y no enum, para que un valor inválido responda con el mensaje común.</summary>
    [Display(Name = "tipoConsulta")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(PrimeraVez, Subsecuente, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? TipoConsulta { get; init; }

    [Display(Name = "motivoConsulta")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.MotivoConsulta, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? MotivoConsulta { get; init; }

    [Display(Name = "padecimientoActual")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.TextoClinico, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? PadecimientoActual { get; init; }

    [Display(Name = "signosVitales")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public SignosVitalesRequest? SignosVitales { get; init; }

    [Display(Name = "exploracionFisica")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.TextoClinico, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? ExploracionFisica { get; init; }

    /// <summary><c>PRIMERA_VEZ</c> → <see cref="Enums.TipoConsulta.PrimeraVez"/>; los textos sin espacios a los lados.</summary>
    public Valoracion AValoracion() => new(
        Enum.Parse<Enums.TipoConsulta>(TipoConsulta!.Replace("_", string.Empty), ignoreCase: true),
        MotivoConsulta!.Trim(),
        PadecimientoActual!.Trim(),
        SignosVitales!.ASignos(),
        ExploracionFisica!.Trim());
}
