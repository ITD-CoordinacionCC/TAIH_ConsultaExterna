using System.ComponentModel.DataAnnotations;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Conexión con otro módulo del hospital: sección <c>Modulos:&lt;Modulo&gt;</c>. La URL llega solo por
/// variable de entorno; el token de servicio lo genera el propio módulo.
/// </summary>
public sealed class OpcionesModuloExterno
{
    public const string Seccion = "Modulos";
    public const string TrabajoSocial = "TrabajoSocial";
    public const string Farmacia = "Farmacia";
    public const string Expediente = "Expediente";
    public const string Imagenologia = "Imagenologia";
    public const string Quirofano = "Quirofano";
    public const string PisoHospitalario = "PisoHospitalario";
    public const string Urgencias = "Urgencias";
    public const int MaximoSegundosEspera = 60;

    [Required]
    public Uri? Url { get; init; }

    [Range(1, MaximoSegundosEspera)]
    public int TimeoutSegundos { get; init; }
}
