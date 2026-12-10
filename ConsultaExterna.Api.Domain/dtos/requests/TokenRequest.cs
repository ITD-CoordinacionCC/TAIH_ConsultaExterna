using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Api.Domain.Constantes;

namespace ConsultaExterna.Api.Domain.dtos.requests;

public sealed class TokenRequest
{
    [Display(Name = "usuario")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.NombreUsuario, ErrorMessage = MensajesError.LongitudMaxima)]
    public string Usuario { get; init; } = string.Empty;

    [Display(Name = "contrasena")]
    [Required(ErrorMessage = MensajesError.Requerido)]
    [MaxLength(Longitudes.Contrasena, ErrorMessage = MensajesError.LongitudMaxima)]
    public string Contrasena { get; init; } = string.Empty;
}
