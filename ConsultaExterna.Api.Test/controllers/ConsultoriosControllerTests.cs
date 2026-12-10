using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class ConsultoriosControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    /// <summary>El catálogo que carga el script, en el orden en que se creó.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionCatalogos, 10, "Consultorio 1", "Consultorio 10")]
    public async Task Listar_ConUsuarioInterno_RegresaLosConsultorios(string usuario, int cantidad, string primero, string ultimo)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.Consultorios);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        var recursos = json.RootElement.GetProperty("data").EnumerateArray().ToList();
        Assert.All(recursos, recurso => Assert.Equal(TiposRecurso.Consultorio, recurso.GetProperty("type").GetString()));
        var nombres = recursos.Select(recurso => recurso.GetProperty("attributes").GetProperty("nombre").GetString()).ToList();
        Assert.Equal(cantidad, nombres.Count);
        Assert.Equal(primero, nombres[0]);
        Assert.Equal(ultimo, nombres[^1]);
    }

    [Theory]
    [InlineData(UsuariosPrueba.ServicioCatalogos)]
    public async Task Listar_ConCuentaDeServicio_Regresa403(string usuario)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.Consultorios);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        Assert.Equal([MensajesError.SinPermiso], await ApiCliente.LeerErroresAsync(respuesta));
    }

    [Theory]
    [InlineData(Rutas.Consultorios)]
    public async Task Listar_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }
}
