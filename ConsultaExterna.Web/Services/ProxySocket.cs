using System.Net.Http.Headers;
using ConsultaExterna.Web.Pages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;

namespace ConsultaExterna.Web.Services;

/// <summary>
/// Reenvía el hub de disponibilidad a la API con el JWT de la cookie de sesión. El navegador se
/// conecta a su propio origen: el token nunca llega al JavaScript y la CSP se queda en 'self'.
/// </summary>
public static class ProxySocket
{
    private const string Ruta = "hub-disponibilidad";
    private const string Cluster = "api";

    public static IServiceCollection AgregarProxySocket(this IServiceCollection services)
    {
        // La dirección de la API sale de las opciones ya validadas, al crear el proveedor.
        services.AddSingleton<IProxyConfigProvider>(proveedor => new InMemoryConfigProvider(
            [
                new RouteConfig
                {
                    RouteId = Ruta,
                    ClusterId = Cluster,
                    AuthorizationPolicy = PoliticasWeb.Recepcion,
                    Match = new RouteMatch { Path = RutasApi.HubDisponibilidad + "/{**resto}" },
                },
            ],
            [
                new ClusterConfig
                {
                    ClusterId = Cluster,
                    Destinations = new Dictionary<string, DestinationConfig>
                    {
                        [Cluster] = new() { Address = proveedor.GetRequiredService<IOptions<OpcionesApi>>().Value.Url },
                    },
                },
            ]));
        services.AddReverseProxy().AddTransforms(contexto => contexto.AddRequestTransform(async transformacion =>
        {
            var token = await transformacion.HttpContext.GetTokenAsync(SesionUsuario.NombreToken);
            transformacion.ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            transformacion.ProxyRequest.Headers.Remove(HeaderNames.Cookie);
        }));
        return services;
    }
}
