using System.ComponentModel.DataAnnotations;

namespace ConsultaExterna.Api.Domain.POCOS;

public sealed class OpcionesJwt
{
    public const string Seccion = "Jwt";
    public const int LongitudMinimaLlave = 64;
    public const int MaximoMinutosVigencia = 1440;

    [Required]
    public string Emisor { get; init; } = string.Empty;

    [Required]
    public string Audiencia { get; init; } = string.Empty;

    [Range(1, MaximoMinutosVigencia)]
    public int MinutosVigencia { get; init; }

    /// <summary>Llave común del hospital; llega solo por variable de entorno (<c>Jwt__LlaveFirma</c>).</summary>
    [Required]
    [MinLength(LongitudMinimaLlave)]
    public string LlaveFirma { get; init; } = string.Empty;
}
