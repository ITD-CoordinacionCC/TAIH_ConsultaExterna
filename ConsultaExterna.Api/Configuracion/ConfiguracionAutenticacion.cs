using System.Text;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ConsultaExterna.Api.Configuracion;

public static class PoliticasAutorizacion
{
    public const string Interna = "Interna";
    public const string Externa = "Externa";
}

public static class ConfiguracionAutenticacion
{
    /// <summary>
    /// JWT común del hospital: valida tokens de cualquier módulo firmados con la llave común. Su
    /// vigencia se valida con el reloj inyectado.
    /// </summary>
    public static IServiceCollection AgregarAutenticacion(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<OpcionesJwt>, TimeProvider>((opciones, jwt, reloj) =>
            {
                opciones.MapInboundClaims = false;
                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Emisor,
                    ValidAudience = jwt.Value.Audiencia,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.LlaveFirma)),
                    NameClaimType = ClaimsToken.Nombre,
                    RoleClaimType = ClaimsToken.Rol,
                    // Solo se revisa la expiración: no todos los módulos incluyen nbf en sus tokens.
                    LifetimeValidator = (_, expira, _, _) => expira.GetValueOrDefault() > reloj.GetUtcNow().UtcDateTime,
                };
                opciones.Events = new JwtBearerEvents
                {
                    // Los WebSockets del navegador no envían encabezados: el token del hub llega en el query string.
                    OnMessageReceived = contexto =>
                    {
                        var esHub = contexto.Request.Path.StartsWithSegments(RutasApi.Hubs);
                        contexto.Token = esHub ? contexto.Request.Query[RutasApi.TokenHub].ToString() : null;
                        return Task.CompletedTask;
                    },
                    OnChallenge = contexto =>
                    {
                        contexto.HandleResponse();
                        return EscritorErrores.EscribirAsync(
                            contexto.Response, StatusCodes.Status401Unauthorized, MensajesError.TokenRequerido);
                    },
                    OnForbidden = contexto => EscritorErrores.EscribirAsync(
                        contexto.Response, StatusCodes.Status403Forbidden, MensajesError.SinPermiso),
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(PoliticasAutorizacion.Interna, politica => politica.RequireRole(
                Roles.Recepcion, Roles.Medico, Roles.JefeServicio))
            .AddPolicy(PoliticasAutorizacion.Externa, politica => politica.RequireRole(Roles.Servicio));

        return services;
    }
}
