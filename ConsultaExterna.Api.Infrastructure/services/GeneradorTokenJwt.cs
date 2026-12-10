using System.Text;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ConsultaExterna.Api.Infrastructure.services;

public sealed class GeneradorTokenJwt(IOptions<OpcionesJwt> opciones, TimeProvider reloj) : IGeneradorToken
{
    private readonly JsonWebTokenHandler manejador = new() { SetDefaultTimesOnTokenCreation = false };

    public TokenResponse Generar(Usuario usuario)
    {
        var configuracion = opciones.Value;
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var expira = ahora.AddMinutes(configuracion.MinutosVigencia);
        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracion.LlaveFirma));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = configuracion.Emisor,
            Audience = configuracion.Audiencia,
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = expira,
            SigningCredentials = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                [ClaimsToken.Sujeto] = usuario.Clave.ToString(),
                [ClaimsToken.Nombre] = usuario.Nombre,
                [ClaimsToken.Rol] = usuario.Rol.ToString(),
            },
        };

        return new TokenResponse(manejador.CreateToken(descriptor), expira, usuario.Rol, usuario.Nombre);
    }
}
