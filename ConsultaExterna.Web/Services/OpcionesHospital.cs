using System.ComponentModel.DataAnnotations;

namespace ConsultaExterna.Web.Services;

public sealed class OpcionesHospital
{
    public const string Seccion = "Hospital";

    /// <summary>Zona horaria IANA del reloj local del hospital, la misma de la API, por ejemplo America/Monterrey.</summary>
    [Required]
    public string ZonaHoraria { get; init; } = string.Empty;
}
