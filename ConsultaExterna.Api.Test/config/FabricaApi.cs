using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace ConsultaExterna.Api.Test.config;

/// <summary>API de pruebas sobre una base PostgreSQL 18 exclusiva y con el reloj fijo.</summary>
public class FabricaApi : WebApplicationFactory<Program>, IAsyncLifetime
{
    /// <summary>Hace las veces de la llave común del hospital: la comparten la API y los módulos falsos.</summary>
    public const string LlaveFirma = "llave-comun-del-hospital-exclusiva-de-las-pruebas-de-consulta-externa";
    public const string Emisor = "hospital-seguridad";
    public const string Audiencia = "hospital-api";
    public static readonly DateTimeOffset Ahora = new(2026, 12, 10, 15, 0, 0, TimeSpan.Zero);

    public FakeTimeProvider Reloj { get; } = new(Ahora);

    /// <summary>Cómo responde el catálogo de Quirófano en esta API; lo cambia la prueba del catálogo.</summary>
    public CatalogoQuirofano CatalogoQuirofano { get; } = new();

    /// <summary>Cadena de la base exclusiva de estas pruebas, para revisar qué se guardó.</summary>
    public string CadenaConexion { get; private set; } = string.Empty;

    protected virtual string NombreBaseDatos => "consultaexterna_pruebas_api";

    public async Task InitializeAsync() => CadenaConexion = await BaseDatosPruebas.PrepararAsync(NombreBaseDatos);

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Las dos cadenas apuntan a la principal: el retraso de la réplica volvería intermitentes las pruebas.
        var ajustes = new Dictionary<string, string>
        {
            ["ConnectionStrings:Escritura"] = CadenaConexion,
            ["ConnectionStrings:Lectura"] = CadenaConexion,
            ["Jwt:LlaveFirma"] = LlaveFirma,
            ["LimitesSolicitudes:Token:Permisos"] = "1000",
            ["Modulos:TrabajoSocial:Url"] = TrabajoSocialFalso.Url,
            // Corto para que la prueba del módulo que no responde no tarde.
            ["Modulos:TrabajoSocial:TimeoutSegundos"] = "1",
            ["Modulos:Farmacia:Url"] = FarmaciaFalso.Url,
            ["Modulos:Farmacia:TimeoutSegundos"] = "1",
            ["Modulos:Expediente:Url"] = ExpedienteFalso.Url,
            ["Modulos:Expediente:TimeoutSegundos"] = "1",
            ["Modulos:Imagenologia:Url"] = ImagenologiaFalso.Url,
            ["Modulos:Imagenologia:TimeoutSegundos"] = "1",
            ["Modulos:Quirofano:Url"] = QuirofanoFalso.Url,
            ["Modulos:Quirofano:TimeoutSegundos"] = "1",
            ["Modulos:PisoHospitalario:Url"] = ReferenciasFalso.UrlPisoHospitalario,
            ["Modulos:PisoHospitalario:TimeoutSegundos"] = "1",
            ["Modulos:Urgencias:Url"] = ReferenciasFalso.UrlUrgencias,
            ["Modulos:Urgencias:TimeoutSegundos"] = "1",
        };
        Ajustar(ajustes);
        foreach (var (clave, valor) in ajustes)
        {
            builder.UseSetting(clave, valor);
        }

        builder.ConfigureTestServices(servicios =>
        {
            servicios.AddSingleton<TimeProvider>(Reloj);
            // Nunca se llama a otro módulo ni a su simulador: responde un handler falso según el contrato.
            servicios.AddHttpClient(nameof(ITrabajoSocialCliente))
                .ConfigurePrimaryHttpMessageHandler(() => new TrabajoSocialFalso());
            servicios.AddHttpClient(nameof(IFarmaciaCliente))
                .ConfigurePrimaryHttpMessageHandler(() => new FarmaciaFalso());
            servicios.AddHttpClient(nameof(IExpedienteCliente))
                .ConfigurePrimaryHttpMessageHandler(() => new ExpedienteFalso());
            servicios.AddHttpClient(nameof(IImagenologiaCliente))
                .ConfigurePrimaryHttpMessageHandler(() => new ImagenologiaFalso());
            servicios.AddHttpClient(nameof(IQuirofanoCliente))
                .ConfigurePrimaryHttpMessageHandler(() => new QuirofanoFalso(CatalogoQuirofano));
            servicios.AddHttpClient(nameof(IPisoHospitalarioCliente))
                .ConfigurePrimaryHttpMessageHandler(() => new ReferenciasFalso(ReferenciasFalso.PrefijoPisoHospitalario));
            servicios.AddHttpClient(nameof(IUrgenciasCliente))
                .ConfigurePrimaryHttpMessageHandler(() => new ReferenciasFalso(ReferenciasFalso.PrefijoUrgencias));
            AjustarServicios(servicios);
        });
    }

    protected virtual void Ajustar(Dictionary<string, string> ajustes)
    {
    }

    protected virtual void AjustarServicios(IServiceCollection servicios)
    {
    }
}
