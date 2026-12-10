using System.Threading.RateLimiting;
using ConsultaExterna.Api.Domain.Constantes;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace ConsultaExterna.Api.Configuracion;

public sealed class OpcionesLimites
{
    public const string Seccion = "LimitesSolicitudes";

    public LimiteVentana General { get; init; } = new();

    public LimiteVentana Token { get; init; } = new();
}

public sealed class LimiteVentana
{
    public int Permisos { get; init; }

    public int VentanaSegundos { get; init; }
}

public static class PoliticasLimite
{
    public const string Token = "token";
}

public static class ConfiguracionLimites
{
    /// <summary>Un límite general por cliente y otro más estricto para <c>POST api/auth/token</c>.</summary>
    public static IServiceCollection AgregarLimites(this IServiceCollection services)
    {
        services.AddOptions<OpcionesLimites>().BindConfiguration(OpcionesLimites.Seccion);
        services.AddRateLimiter(_ => { });
        services.AddOptions<RateLimiterOptions>()
            .Configure<IOptions<OpcionesLimites>>((opciones, limites) =>
            {
                opciones.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
                    contexto => Ventana(contexto, limites.Value.General));
                opciones.AddPolicy(PoliticasLimite.Token, contexto => Ventana(contexto, limites.Value.Token));
                opciones.OnRejected = Rechazar;
            });

        return services;
    }

    private static RateLimitPartition<string> Ventana(HttpContext contexto, LimiteVentana limite) =>
        RateLimitPartition.GetFixedWindowLimiter(
            $"{contexto.Connection.RemoteIpAddress}",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limite.Permisos,
                Window = TimeSpan.FromSeconds(limite.VentanaSegundos),
                QueueLimit = 0,
            });

    private static async ValueTask Rechazar(OnRejectedContext contexto, CancellationToken cancellationToken)
    {
        if (contexto.Lease.TryGetMetadata(MetadataName.RetryAfter, out var esperar))
        {
            contexto.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(esperar.TotalSeconds)).ToString();
        }

        await EscritorErrores.EscribirAsync(
            contexto.HttpContext.Response, StatusCodes.Status429TooManyRequests, MensajesError.LimiteExcedido);
    }
}
