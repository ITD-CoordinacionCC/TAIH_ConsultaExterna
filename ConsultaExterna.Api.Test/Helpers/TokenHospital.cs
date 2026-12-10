using System.Text;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.config;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>Tokens con la configuración común del hospital, como los generan los demás módulos.</summary>
public static class TokenHospital
{
    private static readonly JsonWebTokenHandler Manejador = new() { SetDefaultTimesOnTokenCreation = false };

    /// <summary>Token vigente a la hora del reloj fijo de las pruebas, firmado con la llave común.</summary>
    public static string Crear(string emisor, string audiencia, string rol, string modulo) =>
        Manejador.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = emisor,
            Audience = audiencia,
            IssuedAt = FabricaApi.Ahora.UtcDateTime,
            Expires = FabricaApi.Ahora.UtcDateTime.AddMinutes(60),
            SigningCredentials = new SigningCredentials(Llave, SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object> { [ClaimsToken.Rol] = rol, [ClaimsToken.Modulo] = modulo },
        });

    /// <summary>
    /// Valida un token como lo hace cualquier módulo: firma, emisor y audiencia comunes. La vigencia
    /// no se revisa porque el token se emitió con el reloj fijo de las pruebas.
    /// </summary>
    public static Task<TokenValidationResult> ValidarAsync(string? token) =>
        Manejador.ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = FabricaApi.Emisor,
            ValidAudience = FabricaApi.Audiencia,
            IssuerSigningKey = Llave,
            ValidateLifetime = false,
        });

    private static SymmetricSecurityKey Llave => new(Encoding.UTF8.GetBytes(FabricaApi.LlaveFirma));
}
