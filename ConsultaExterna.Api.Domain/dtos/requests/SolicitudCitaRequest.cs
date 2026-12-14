using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.dtos.requests;

/// <summary>
/// Solicitud de cita de otro módulo (REC-003) en el sobre <c>{ "data": { "type", "attributes" } }</c>.
/// Lo que no se usa, como <c>type</c> o <c>medicoSolicitanteUuid</c>, se ignora.
/// </summary>
public sealed class SolicitudCitaRequest
{
    [Display(Name = "data")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public DatosSolicitudCitaRequest? Data { get; init; }

    /// <summary>La solicitud ya validada, con los textos sin espacios a los lados.</summary>
    public NuevaSolicitudCita ASolicitud()
    {
        var atributos = Data!.Attributes!;
        return new NuevaSolicitudCita(
            atributos.ModuloOrigen!.Trim(),
            atributos.FolioReferencia!.Trim(),
            atributos.PacienteUuid!.Value,
            atributos.Especialidad!.Trim(),
            atributos.FechaSugerida!.Value,
            atributos.Motivo!.Trim());
    }
}

public sealed class DatosSolicitudCitaRequest
{
    [Display(Name = "attributes")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public AtributosSolicitudCitaRequest? Attributes { get; init; }
}

public sealed class AtributosSolicitudCitaRequest
{
    [Display(Name = "moduloOrigen")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.ModuloOrigen, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? ModuloOrigen { get; init; }

    [Display(Name = "folioReferencia")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.Folio, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? FolioReferencia { get; init; }

    /// <summary>Clave del paciente en Trabajo Social, como en REC-001.</summary>
    [Display(Name = "pacienteUuid")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public Guid? PacienteUuid { get; init; }

    /// <summary>Nombre de la especialidad en el catálogo de Consulta Externa, como "Medicina Interna".</summary>
    [Display(Name = "especialidad")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.NombreEspecialidad, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Especialidad { get; init; }

    [Display(Name = "fechaSugerida")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    public DateOnly? FechaSugerida { get; init; }

    [Display(Name = "motivo")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.MotivoCita, ErrorMessage = MensajesError.LongitudMaxima)]
    public string? Motivo { get; init; }
}
