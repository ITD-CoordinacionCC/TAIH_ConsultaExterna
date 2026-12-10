using Microsoft.Extensions.DependencyInjection;

namespace ConsultaExterna.Api.Application;

public static class DependencyContainer
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddMediatR(configuracion => configuracion.RegisterServicesFromAssembly(typeof(DependencyContainer).Assembly));
}
