using Microsoft.OpenApi;

namespace ConsultaExterna.Api.Configuracion;

public static class ConfiguracionSwagger
{
    private const string Esquema = "Bearer";
    private const string Interna = "interna";
    private const string ExternaV1 = "externa-v1";

    /// <summary>Rutas que entran en cada documento; el token aparece en los dos.</summary>
    private static readonly Dictionary<string, List<string>> Prefijos = new()
    {
        [Interna] = [RutasApi.Interna, RutasApi.Auth],
        [ExternaV1] = [RutasApi.ExternaV1, RutasApi.Auth],
    };

    public static IServiceCollection AgregarSwagger(this IServiceCollection services) =>
        services.AddSwaggerGen(opciones =>
        {
            opciones.SwaggerDoc(Interna, new OpenApiInfo { Title = "Consulta Externa · API interna", Version = Interna });
            opciones.SwaggerDoc(ExternaV1, new OpenApiInfo { Title = "Consulta Externa · API externa", Version = "v1" });
            opciones.DocInclusionPredicate((documento, api) =>
                Prefijos[documento].Exists(prefijo => api.RelativePath!.StartsWith(prefijo, StringComparison.Ordinal)));
            opciones.AddSecurityDefinition(Esquema, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Token de POST api/auth/token",
            });
            opciones.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(Esquema, documento)] = [],
            });
        });

    public static WebApplication UsarSwagger(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(opciones =>
        {
            opciones.SwaggerEndpoint($"/swagger/{Interna}/swagger.json", "Interna");
            opciones.SwaggerEndpoint($"/swagger/{ExternaV1}/swagger.json", "Externa v1");
            opciones.DefaultModelsExpandDepth(-1);
        });

        return app;
    }
}
