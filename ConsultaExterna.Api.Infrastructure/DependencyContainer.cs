using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Infrastructure.Context;
using ConsultaExterna.Api.Infrastructure.Repository;
using ConsultaExterna.Api.Infrastructure.services;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace ConsultaExterna.Api.Infrastructure;

public static class DependencyContainer
{
    private const string SeccionConexiones = "ConnectionStrings";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        services.AddKeyedSingleton(NombresConexion.Escritura, (proveedor, _) => CrearOrigen(proveedor, NombresConexion.Escritura));
        services.AddKeyedSingleton(NombresConexion.Lectura, (proveedor, _) => CrearOrigen(proveedor, NombresConexion.Lectura));
        services.AddSingleton<IConexionesBaseDatos, ConexionesBaseDatos>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUsuariosRepository, UsuariosRepository>();
        services.AddScoped<IMedicosRepository, MedicosRepository>();
        services.AddScoped<IHorariosRepository, HorariosRepository>();
        services.AddScoped<IEspaciosRepository, EspaciosRepository>();

        services.AddOptions<OpcionesJwt>()
            .BindConfiguration(OpcionesJwt.Seccion)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IGeneradorToken, GeneradorTokenJwt>();

        services.AddOptions<OpcionesHospital>()
            .BindConfiguration(OpcionesHospital.Seccion)
            .ValidateDataAnnotations()
            .Validate(
                opciones => TimeZoneInfo.TryFindSystemTimeZoneById(opciones.ZonaHoraria, out _),
                "Hospital:ZonaHoraria debe ser una zona horaria IANA que exista en el sistema.")
            .ValidateOnStart();
        services.AddSingleton<IRelojHospital, RelojHospital>();

        return services;
    }

    private static NpgsqlDataSource CrearOrigen(IServiceProvider proveedor, string nombre)
    {
        var cadena = proveedor.GetRequiredService<IConfiguration>()
            .GetRequiredSection(ConfigurationPath.Combine(SeccionConexiones, nombre)).Value;
        return NpgsqlDataSource.Create(cadena!);
    }
}
