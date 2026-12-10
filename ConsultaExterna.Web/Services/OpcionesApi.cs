using System.ComponentModel.DataAnnotations;

namespace ConsultaExterna.Web.Services;

public sealed class OpcionesApi
{
    public const string Seccion = "Api";
    public const int MaximoTimeoutSegundos = 120;

    [Required]
    [Url]
    public string Url { get; init; } = string.Empty;

    [Range(1, MaximoTimeoutSegundos)]
    public int TimeoutSegundos { get; init; }
}
