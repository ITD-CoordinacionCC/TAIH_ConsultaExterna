using System.ComponentModel.DataAnnotations;

namespace ConsultaExterna.Api.Domain.POCOS;

public sealed class OpcionesHospital
{
    public const string Seccion = "Hospital";

    /// <summary>Zona horaria IANA del reloj local del hospital, por ejemplo America/Monterrey.</summary>
    [Required]
    public string ZonaHoraria { get; init; } = string.Empty;
}
