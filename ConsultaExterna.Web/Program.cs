using ConsultaExterna.Web.Pages;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

const string PoliticaContenido =
    "default-src 'self'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'; object-src 'none'";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(opciones =>
{
    opciones.Conventions.AuthorizeFolder("/");
    opciones.Conventions.AllowAnonymousToPage(Paginas.IniciarSesion);
    opciones.Conventions.AllowAnonymousToPage(Paginas.Error);
});

// La sesión vence junto con el JWT, medida con el reloj inyectado.
builder.Services.TryAddSingleton(TimeProvider.System);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
    .Configure<TimeProvider>((opciones, reloj) =>
    {
        opciones.LoginPath = Paginas.IniciarSesion;
        opciones.SlidingExpiration = false;
        opciones.TimeProvider = reloj;
        opciones.Cookie.Name = SesionUsuario.NombreCookie;
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        opciones.Cookie.SameSite = SameSiteMode.Strict;
    });
// Secure cuando la petición llega por HTTPS; con Always, el antifalsificación falla en HTTP.
builder.Services.AddAntiforgery(opciones =>
{
    opciones.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    opciones.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services.AddOptions<OpcionesApi>()
    .BindConfiguration(OpcionesApi.Seccion)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHttpClient<IAuthService, AuthService>((proveedor, cliente) =>
{
    var api = proveedor.GetRequiredService<IOptions<OpcionesApi>>().Value;
    cliente.BaseAddress = new Uri(api.Url);
    cliente.Timeout = TimeSpan.FromSeconds(api.TimeoutSegundos);
});
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler(Paginas.Error);
app.Use(async (contexto, siguiente) =>
{
    contexto.Response.Headers.ContentSecurityPolicy = PoliticaContenido;
    contexto.Response.Headers.XContentTypeOptions = "nosniff";
    await siguiente();
});
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.MapHealthChecks("/salud");

app.Run();
