using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Infrastructure.Context;
using ConsultaExterna.Api.Infrastructure.Repository;
using ConsultaExterna.Api.Infrastructure.services;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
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
        services.AddScoped<ICitasRepository, CitasRepository>();
        services.AddScoped<IConsultasRepository, ConsultasRepository>();
        services.AddScoped<ICie10Repository, Cie10Repository>();
        services.AddScoped<INotasEvolucionRepository, NotasEvolucionRepository>();
        services.AddScoped<IRecetasRepository, RecetasRepository>();
        services.AddScoped<ISolicitudesEstudioRepository, SolicitudesEstudioRepository>();
        services.AddScoped<IReferenciasRepository, ReferenciasRepository>();
        services.AddScoped<ISolicitudesCitaRepository, SolicitudesCitaRepository>();

        services.AddOptions<OpcionesJwt>()
            .BindConfiguration(OpcionesJwt.Seccion)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IGeneradorToken, GeneradorTokenJwt>();
        services.AddTransient<TokenServicioHandler>();

        services.AddOptions<OpcionesHospital>()
            .BindConfiguration(OpcionesHospital.Seccion)
            .ValidateDataAnnotations()
            .Validate(
                opciones => TimeZoneInfo.TryFindSystemTimeZoneById(opciones.ZonaHoraria, out _),
                "Hospital:ZonaHoraria debe ser una zona horaria IANA que exista en el sistema.")
            .ValidateOnStart();
        services.AddSingleton<IRelojHospital, RelojHospital>();

        services.AgregarModuloExterno<ITrabajoSocialCliente, TrabajoSocialCliente>(OpcionesModuloExterno.TrabajoSocial);
        services.AgregarModuloExterno<IFarmaciaCliente, FarmaciaCliente>(OpcionesModuloExterno.Farmacia);
        services.AgregarModuloExterno<IExpedienteCliente, ExpedienteCliente>(OpcionesModuloExterno.Expediente);
        services.AgregarModuloExterno<IImagenologiaCliente, ImagenologiaCliente>(OpcionesModuloExterno.Imagenologia);
        services.AgregarModuloExterno<IQuirofanoCliente, QuirofanoCliente>(OpcionesModuloExterno.Quirofano);
        services.AgregarModuloExterno<IPisoHospitalarioCliente, PisoHospitalarioCliente>(OpcionesModuloExterno.PisoHospitalario);
        services.AgregarModuloExterno<IUrgenciasCliente, UrgenciasCliente>(OpcionesModuloExterno.Urgencias);

        // Los servicios destino de las referencias (CU-18) son los mismos clientes tipados.
        services.AddTransient<IDestinoReferencia>(proveedor => proveedor.GetRequiredService<ITrabajoSocialCliente>());
        services.AddTransient<IDestinoReferencia>(proveedor => proveedor.GetRequiredService<IQuirofanoCliente>());
        services.AddTransient<IDestinoReferencia>(proveedor => proveedor.GetRequiredService<IPisoHospitalarioCliente>());
        services.AddTransient<IDestinoReferencia>(proveedor => proveedor.GetRequiredService<IUrgenciasCliente>());

        return services;
    }

    /// <summary>
    /// Cliente HTTP tipado de otro módulo, con la URL y el tiempo de espera de
    /// <c>Modulos:&lt;modulo&gt;</c> y el token de servicio de Consulta Externa. Las opciones se
    /// validan al arrancar.
    /// </summary>
    private static void AgregarModuloExterno<TCliente, TImplementacion>(this IServiceCollection services, string modulo)
        where TCliente : class
        where TImplementacion : class, TCliente
    {
        services.AddOptions<OpcionesModuloExterno>(modulo)
            .BindConfiguration(ConfigurationPath.Combine(OpcionesModuloExterno.Seccion, modulo))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddHttpClient<TCliente, TImplementacion>((proveedor, cliente) =>
        {
            var opciones = proveedor.GetRequiredService<IOptionsMonitor<OpcionesModuloExterno>>().Get(modulo);
            cliente.BaseAddress = opciones.Url;
            cliente.Timeout = TimeSpan.FromSeconds(opciones.TimeoutSegundos);
        }).AddHttpMessageHandler<TokenServicioHandler>();
    }

    private static NpgsqlDataSource CrearOrigen(IServiceProvider proveedor, string nombre)
    {
        var cadena = proveedor.GetRequiredService<IConfiguration>()
            .GetRequiredSection(ConfigurationPath.Combine(SeccionConexiones, nombre)).Value;
        return NpgsqlDataSource.Create(cadena!);
    }
}
