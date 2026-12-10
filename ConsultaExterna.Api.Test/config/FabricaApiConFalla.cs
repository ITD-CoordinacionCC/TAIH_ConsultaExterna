using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Test.Fallas;
using Microsoft.Extensions.DependencyInjection;

namespace ConsultaExterna.Api.Test.config;

/// <summary>API cuyos repositorios de espacios, de citas y de partidas de receta fallan a mitad del guardado, para probar el rollback.</summary>
public sealed class FabricaApiConFalla : FabricaApi
{
    protected override void AjustarServicios(IServiceCollection servicios)
    {
        servicios.AddScoped<IRepository<Espacio>, EspaciosRepositoryConFalla>();
        servicios.AddScoped<IEspaciosRepository, EspaciosRepositoryConFallaAlMarcar>();
        servicios.AddScoped<ICitasRepository, CitasRepositoryConFallaAlCambiarEstado>();
        servicios.AddScoped<IRepository<PartidaReceta>, PartidasRecetaRepositoryConFalla>();
    }
}
