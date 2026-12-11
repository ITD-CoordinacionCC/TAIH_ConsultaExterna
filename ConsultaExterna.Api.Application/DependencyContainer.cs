using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Commands.CerrarConsulta;
using ConsultaExterna.Api.Application.Commands.EmitirReceta;
using ConsultaExterna.Api.Application.Commands.IniciarConsulta;
using ConsultaExterna.Api.Application.Commands.ProgramarHorario;
using ConsultaExterna.Api.Application.Commands.ReferirPaciente;
using ConsultaExterna.Api.Application.Commands.RegistrarAccionPreventiva;
using ConsultaExterna.Api.Application.Commands.RegistrarDiagnostico;
using ConsultaExterna.Api.Application.Commands.RegistrarNotaEvolucion;
using ConsultaExterna.Api.Application.Commands.SolicitarEstudio;
using Microsoft.Extensions.DependencyInjection;

namespace ConsultaExterna.Api.Application;

public static class DependencyContainer
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services
            .AddMediatR(configuracion => configuracion.RegisterServicesFromAssembly(typeof(DependencyContainer).Assembly))
            .AddScoped<RepositoriosHorario>()
            .AddScoped<DatosCita>()
            .AddScoped<DatosConsulta>()
            .AddScoped<DatosDiagnostico>()
            .AddScoped<DatosNotaEvolucion>()
            .AddScoped<DatosAccionPreventiva>()
            .AddScoped<DatosCierre>()
            .AddScoped<DatosReceta>()
            .AddScoped<DatosEstudio>()
            .AddScoped<DatosReferencia>();
}
