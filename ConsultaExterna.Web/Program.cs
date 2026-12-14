using ConsultaExterna.Web.Pages;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

const string PoliticaContenido =
    "default-src 'self'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'; object-src 'none'";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(opciones =>
{
    opciones.Conventions.AuthorizeFolder("/");
    opciones.Conventions.AuthorizeFolder(Paginas.CarpetaHorarios, PoliticasWeb.JefeServicio);
    opciones.Conventions.AuthorizeFolder(Paginas.CarpetaIndicadores, PoliticasWeb.JefeServicio);
    opciones.Conventions.AuthorizeFolder(Paginas.CarpetaCitas, PoliticasWeb.Recepcion);
    opciones.Conventions.AuthorizeFolder(Paginas.CarpetaAgenda, PoliticasWeb.Medico);
    opciones.Conventions.AuthorizeFolder(Paginas.CarpetaMedicamentos, PoliticasWeb.Medico);
    opciones.Conventions.AuthorizeFolder(Paginas.CarpetaConsultas, PoliticasWeb.Medico);
    opciones.Conventions.AllowAnonymousToPage(Paginas.IniciarSesion);
    opciones.Conventions.AllowAnonymousToPage(Paginas.Error);
});

// La sesión vence junto con el JWT, medida con el reloj inyectado.
builder.Services.TryAddSingleton(TimeProvider.System);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(PoliticasWeb.JefeServicio, politica => politica.RequireRole(RolesApi.JefeServicio))
    .AddPolicy(PoliticasWeb.Recepcion, politica => politica.RequireRole(RolesApi.Recepcion))
    .AddPolicy(PoliticasWeb.Medico, politica => politica.RequireRole(RolesApi.Medico));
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
        // Con sesión pero sin el rol, la página responde 403 en lugar de redirigir.
        opciones.Events.OnRedirectToAccessDenied = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
// El mensaje que una página deja a la siguiente (TempData) viaja en una cookie con las mismas reglas
// que la del antifalsificación.
builder.Services.Configure<CookieTempDataProviderOptions>(opciones =>
{
    opciones.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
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
builder.Services.AddOptions<OpcionesHospital>()
    .BindConfiguration(OpcionesHospital.Seccion)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddSingleton<RelojHospital>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<TokenApiHandler>();
builder.Services.AddHttpClient<IAuthService, AuthService>(ConfigurarClienteApi);
builder.Services.AddHttpClient<IMedicosService, MedicosService>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IConsultoriosService, ConsultoriosService>(ConfigurarClienteApi)
    .AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IHorariosService, HorariosService>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IEspecialidadesService, EspecialidadesService>(ConfigurarClienteApi)
    .AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IEspaciosService, EspaciosService>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IIndicadoresService, IndicadoresService>(ConfigurarClienteApi)
    .AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IEstudiosService, EstudiosService>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IPacientesService, PacientesService>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<ICitasService, CitasService>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<ISolicitudesCitaService, SolicitudesCitaService>(ConfigurarClienteApi)
    .AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IAgendaService, AgendaService>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IMedicamentosService, MedicamentosService>(ConfigurarClienteApi)
    .AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IConsultasService, ConsultasService>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<ICie10Service, Cie10Service>(ConfigurarClienteApi).AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AddHttpClient<IProcedimientosQuirurgicosService, ProcedimientosQuirurgicosService>(ConfigurarClienteApi)
    .AddHttpMessageHandler<TokenApiHandler>();
builder.Services.AgregarProxySocket();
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
app.MapReverseProxy();
app.MapHealthChecks("/salud");

app.Run();

// Todos los clientes llaman a la API interna con la URL y el tiempo de espera de la configuración.
static void ConfigurarClienteApi(IServiceProvider proveedor, HttpClient cliente)
{
    var api = proveedor.GetRequiredService<IOptions<OpcionesApi>>().Value;
    cliente.BaseAddress = new Uri(api.Url);
    cliente.Timeout = TimeSpan.FromSeconds(api.TimeoutSegundos);
}
