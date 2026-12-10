using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Test.Fallas;
using Microsoft.Extensions.DependencyInjection;

namespace ConsultaExterna.Api.Test.config;

/// <summary>API cuyo repositorio de espacios falla a mitad del guardado, para probar el rollback.</summary>
public sealed class FabricaApiConFalla : FabricaApi
{
    protected override void AjustarServicios(IServiceCollection servicios) =>
        servicios.AddScoped<IRepository<Espacio>, EspaciosRepositoryConFalla>();
}
