using System.Net;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Pages;
using ConsultaExterna.Web.Test.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Net.Http.Headers;
using Yarp.ReverseProxy.Forwarder;

namespace ConsultaExterna.Web.Test.config;

/// <summary>La Web de pruebas, con sus clientes HTTP conectados al servidor de pruebas de la API.</summary>
public sealed class FabricaWeb : WebApplicationFactory<IndexModel>, IAsyncLifetime
{
    private readonly FabricaApiParaWeb api = new();

    public Task InitializeAsync() => api.InitializeAsync();

    async Task IAsyncLifetime.DisposeAsync() => await api.DisposeAsync();

    /// <summary>Cómo responde el catálogo de Quirófano a la API de pruebas.</summary>
    public CatalogoQuirofano CatalogoQuirofano => api.CatalogoQuirofano;

    /// <summary>Cadena de la base de la API de pruebas, para revisar qué se guardó.</summary>
    public string CadenaConexion => api.CadenaConexion;

    private static readonly Uri Direccion = new("https://localhost");

    /// <summary>Cliente por HTTPS, porque las cookies de la sesión y del antifalsificación son Secure.</summary>
    public HttpClient CrearCliente() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = Direccion,
        AllowAutoRedirect = false,
    });

    /// <summary>Cliente que guarda sus cookies en <paramref name="cookies"/>, para usarlas también en el socket.</summary>
    public HttpClient CrearCliente(CookieContainer cookies) => CreateDefaultClient(Direccion, new CookieContainerHandler(cookies));

    /// <summary>
    /// Conexión al hub por el proxy de la Web con la cookie de sesión, como la abre la página. Usa long
    /// polling porque el servidor de pruebas no reenvía WebSockets a través del proxy.
    /// </summary>
    public HubConnection ConectarHub(CookieContainer cookies) =>
        new HubConnectionBuilder()
            .WithUrl(new Uri(Direccion, RutasWeb.HubDisponibilidad), opciones =>
            {
                opciones.Transports = HttpTransportType.LongPolling;
                opciones.HttpMessageHandlerFactory = _ => Server.CreateHandler();
                opciones.Headers[HeaderNames.Cookie] = cookies.GetCookieHeader(Direccion);
            })
            .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Api:Url", "http://localhost");
        builder.ConfigureTestServices(servicios =>
        {
            servicios.AddSingleton<TimeProvider>(api.Reloj);
            servicios.ConfigureHttpClientDefaults(cliente =>
                cliente.ConfigurePrimaryHttpMessageHandler(() => api.Server.CreateHandler()));
            servicios.AddSingleton<IForwarderHttpClientFactory>(new ClienteProxyPruebas(() => api.Server.CreateHandler()));
        });
    }
}
