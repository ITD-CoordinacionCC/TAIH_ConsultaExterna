using System.Security.Claims;
using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ConsultaExterna.Web.Services;

/// <summary>Arma la sesión de la Web: el JWT viaja cifrado dentro de la cookie y vence con él.</summary>
public static class SesionUsuario
{
    public const string NombreCookie = "ConsultaExterna.Sesion";
    public const string NombreToken = "access_token";

    public static (ClaimsPrincipal Usuario, AuthenticationProperties Propiedades) Crear(TokenModel token)
    {
        var identidad = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, token.Nombre), new Claim(ClaimTypes.Role, token.Rol)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        var propiedades = new AuthenticationProperties
        {
            ExpiresUtc = new DateTimeOffset(token.ExpiraEn),
            IsPersistent = false,
        };
        propiedades.StoreTokens([new AuthenticationToken { Name = NombreToken, Value = token.Token }]);
        return (new ClaimsPrincipal(identidad), propiedades);
    }
}
