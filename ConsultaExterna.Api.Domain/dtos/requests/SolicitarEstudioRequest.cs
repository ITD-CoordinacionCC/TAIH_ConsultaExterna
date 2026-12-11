using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Estudio de imagen por solicitar en la consulta: tipo, región anatómica, justificación clínica y prioridad.</summary>
public sealed class SolicitarEstudioRequest
{
    public const string Radiografia = "RADIOGRAFIA";
    public const string Ultrasonido = "ULTRASONIDO";
    public const string Tomografia = "TOMOGRAFIA";
    public const string Resonancia = "RESONANCIA";
    public const string Ordinaria = "ORDINARIA";
    public const string Preferente = "PREFERENTE";

    /// <summary>
    /// Texto y no enum, para que un valor inválido responda con el mensaje común. Los catálogos admiten
    /// nulo para que un campo que falta solo responda que es obligatorio.
    /// </summary>
    [Display(Name = "tipoEstudio")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(null, Radiografia, Ultrasonido, Tomografia, Resonancia, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? TipoEstudio { get; init; }

    [Display(Name = "regionAnatomica")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.RegionAnatomica, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? RegionAnatomica { get; init; }

    [Display(Name = "justificacionClinica")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.JustificacionClinica, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? JustificacionClinica { get; init; }

    [Display(Name = "prioridad")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(null, Ordinaria, Preferente, ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? Prioridad { get; init; }

    /// <summary>El estudio ya validado, con la región y la justificación sin espacios a los lados.</summary>
    public NuevoEstudio AEstudio() => new(
        Enum.Parse<Enums.TipoEstudio>(TipoEstudio!, ignoreCase: true),
        RegionAnatomica!.Trim(),
        JustificacionClinica!.Trim(),
        Enum.Parse<PrioridadEstudio>(Prioridad!, ignoreCase: true));
}
