using ConsultaExterna.Api.Application;
using ConsultaExterna.Api.Configuracion;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Hubs;
using ConsultaExterna.Api.Infrastructure;
using ConsultaExterna.Api.Salud;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure()
    .AgregarControladores()
    .AgregarAutenticacion()
    .AgregarLimites()
    .AgregarSwagger()
    .AddSingleton<INotificadorDisponibilidad, NotificadorDisponibilidad>()
    .AddSignalR().Services
    .AddHealthChecks()
    .AddCheck<VerificacionBaseDatos>(nameof(VerificacionBaseDatos));

var app = builder.Build();

app.UseExceptionHandler(errores => errores.Run(contexto => EscritorErrores.EscribirAsync(
    contexto.Response, StatusCodes.Status500InternalServerError, MensajesError.ErrorInesperado)));
app.UsarSwagger();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();
app.MapHub<DisponibilidadHub>(RutasApi.HubDisponibilidad);
app.MapHealthChecks(RutasApi.Salud).AllowAnonymous().DisableRateLimiting();

app.Run();
