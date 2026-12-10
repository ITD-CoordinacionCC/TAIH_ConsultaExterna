using System.ComponentModel.DataAnnotations;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Conexión con otro módulo del hospital: sección <c>Modulos:&lt;Modulo&gt;</c>. La URL y el token
/// llegan solo por variables de entorno.
/// </summary>
public sealed class OpcionesModuloExterno
{
    public const string Seccion = "Modulos";
    public const string TrabajoSocial = "TrabajoSocial";
    public const int MaximoSegundosEspera = 60;

    [Required]
    public Uri? Url { get; init; }

    [Range(1, MaximoSegundosEspera)]
    public int TimeoutSegundos { get; init; }

    /// <summary>Token Bearer de la cuenta de servicio; si está vacío, las solicitudes van sin token.</summary>
    public string? Token { get; init; }
}
