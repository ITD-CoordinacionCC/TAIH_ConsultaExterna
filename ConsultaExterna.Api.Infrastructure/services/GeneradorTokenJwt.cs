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

/// <summary>JWT con la configuración común del hospital: HS256, la llave común, su emisor y su audiencia.</summary>
public sealed class GeneradorTokenJwt(IOptions<OpcionesJwt> opciones, TimeProvider reloj) : IGeneradorToken
{
    private readonly JsonWebTokenHandler manejador = new() { SetDefaultTimesOnTokenCreation = false };

    public TokenResponse Generar(Usuario usuario)
    {
        var (token, expira) = Crear(new Dictionary<string, object>
        {
            [ClaimsToken.Sujeto] = usuario.Clave.ToString(),
            [ClaimsToken.Nombre] = usuario.Nombre,
            [ClaimsToken.Rol] = usuario.Rol,
            [ClaimsToken.Modulo] = ModuloHospital.Codigo,
        });
        return new TokenResponse(token, expira, usuario.Rol, usuario.Nombre);
    }

    public string GenerarServicio() =>
        Crear(new Dictionary<string, object>
        {
            [ClaimsToken.Sujeto] = ModuloHospital.ClientId,
            [ClaimsToken.Rol] = Roles.Servicio,
            [ClaimsToken.Modulo] = ModuloHospital.Codigo,
        }).Token;

    private (string Token, DateTime Expira) Crear(Dictionary<string, object> claims)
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
            Claims = claims,
        };

        return (manejador.CreateToken(descriptor), expira);
    }
}
