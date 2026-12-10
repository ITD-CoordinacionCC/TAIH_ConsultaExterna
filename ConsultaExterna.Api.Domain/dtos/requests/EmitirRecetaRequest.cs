using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>Receta por emitir en la consulta: de una a cinco partidas.</summary>
public sealed class EmitirRecetaRequest
{
    [Display(Name = "partidas")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Length(Limites.PartidasMinimas, Limites.PartidasMaximas, ErrorMessage = MensajesError.CantidadElementos)]
    public List<PartidaRecetaRequest>? Partidas { get; init; }

    /// <summary>Las partidas ya validadas.</summary>
    public List<NuevaPartida> APartidas() => Partidas!.ConvertAll(partida => partida.APartida());
}

/// <summary>Medicamento del cuadro básico con su dosis, vía, frecuencia en horas, duración en días y cantidad.</summary>
public sealed class PartidaRecetaRequest
{
    public const string Oral = "ORAL";
    public const string Sublingual = "SUBLINGUAL";
    public const string Intravenosa = "INTRAVENOSA";
    public const string Intramuscular = "INTRAMUSCULAR";
    public const string Subcutanea = "SUBCUTANEA";
    public const string Topica = "TOPICA";
    public const string Inhalada = "INHALADA";
    public const string Oftalmica = "OFTALMICA";
    public const string Otica = "OTICA";
    public const string Nasal = "NASAL";
    public const string Rectal = "RECTAL";
    public const string Vaginal = "VAGINAL";

    [Display(Name = "claveMedicamento")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.ClaveMedicamento, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? ClaveMedicamento { get; init; }

    [Display(Name = "dosis")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.Dosis, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Dosis { get; init; }

    /// <summary>Texto y no enum, para que un valor inválido responda con el mensaje común.</summary>
    [Display(Name = "viaAdministracion")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [AllowedValues(
        Oral, Sublingual, Intravenosa, Intramuscular, Subcutanea, Topica, Inhalada, Oftalmica, Otica, Nasal, Rectal, Vaginal,
        ErrorMessage = MensajesError.ValorNoPermitido)]
    public string? ViaAdministracion { get; init; }

    [Display(Name = "frecuenciaHoras")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.FrecuenciaHorasMinima, Limites.FrecuenciaHorasMaxima, ErrorMessage = MensajesError.Rango)]
    public int? FrecuenciaHoras { get; init; }

    [Display(Name = "duracionDias")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.DuracionDiasMinima, Limites.DuracionDiasMaxima, ErrorMessage = MensajesError.Rango)]
    public int? DuracionDias { get; init; }

    [Display(Name = "cantidad")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [Range(Limites.CantidadMinima, Limites.CantidadMaxima, ErrorMessage = MensajesError.Rango)]
    public int? Cantidad { get; init; }

    /// <summary>La clave y la dosis sin espacios a los lados.</summary>
    public NuevaPartida APartida() => new(
        ClaveMedicamento!.Trim(),
        Dosis!.Trim(),
        Enum.Parse<Enums.ViaAdministracion>(ViaAdministracion!, ignoreCase: true),
        FrecuenciaHoras!.Value,
        DuracionDias!.Value,
        Cantidad!.Value);
}
