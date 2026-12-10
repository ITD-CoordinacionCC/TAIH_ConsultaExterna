using ConsultaExterna.Web.Pages;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ConsultaExterna.Web.Test.config;

/// <summary>La Web de pruebas, con sus clientes HTTP conectados al servidor de pruebas de la API.</summary>
public sealed class FabricaWeb : WebApplicationFactory<IndexModel>, IAsyncLifetime
{
    private readonly FabricaApiParaWeb api = new();

    public Task InitializeAsync() => api.InitializeAsync();

    async Task IAsyncLifetime.DisposeAsync() => await api.DisposeAsync();

    /// <summary>Cliente por HTTPS, porque las cookies de la sesión y del antifalsificación son Secure.</summary>
    public HttpClient CrearCliente() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false,
    });

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Api:Url", "http://localhost");
        builder.ConfigureTestServices(servicios =>
        {
            servicios.AddSingleton<TimeProvider>(api.Reloj);
            servicios.AddHttpClient<IAuthService, AuthService>()
                .ConfigurePrimaryHttpMessageHandler(() => api.Server.CreateHandler());
        });
    }
}
