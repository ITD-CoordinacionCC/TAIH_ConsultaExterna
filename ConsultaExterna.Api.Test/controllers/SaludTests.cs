using System.Net;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class SaludTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    [Theory]
    [InlineData(Rutas.Salud, "Healthy")]
    public async Task Salud_ConBaseDatos_RegresaSana(string ruta, string estado)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(estado, await respuesta.Content.ReadAsStringAsync());
    }
}
