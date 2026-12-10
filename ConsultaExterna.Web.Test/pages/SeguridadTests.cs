using System.Net;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class SeguridadTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    [Theory]
    [InlineData(RutasWeb.IniciarSesion, "default-src 'self'")]
    public async Task Paginas_EnvianLaPoliticaDeContenido(string ruta, string politica)
    {
        using var respuesta = await new ClienteWeb(fabrica.CrearCliente()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.StartsWith(politica, respuesta.Headers.GetValues("Content-Security-Policy").Single());
    }

    [Theory]
    [InlineData(RutasWeb.Bootstrap)]
    [InlineData(RutasWeb.Salud)]
    public async Task RecursosPropios_SeSirvenSinSesion(string ruta)
    {
        using var respuesta = await new ClienteWeb(fabrica.CrearCliente()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }
}
