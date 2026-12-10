using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class MedicosControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    /// <summary>Solo aparecen los usuarios registrados como médicos del catálogo, con su especialidad.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionCatalogos, UsuariosPrueba.MedicoAgenda, "Medicina General", UsuariosPrueba.NombreMedicoToken)]
    public async Task Listar_ConUsuarioInterno_RegresaLosMedicosConSuEspecialidad(
        string usuario, string medico, string especialidad, string usuarioSinCatalogo)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.Medicos);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        var recursos = json.RootElement.GetProperty("data").EnumerateArray().ToList();
        Assert.All(recursos, recurso => Assert.Equal(TiposRecurso.Medico, recurso.GetProperty("type").GetString()));
        var especialidades = recursos.Select(recurso => recurso.GetProperty("attributes")).ToDictionary(
            atributos => atributos.GetProperty("nombre").GetString()!,
            atributos => atributos.GetProperty("especialidad").GetString());
        Assert.Equal(especialidad, especialidades[medico]);
        Assert.DoesNotContain(usuarioSinCatalogo, especialidades.Keys);
    }

    [Theory]
    [InlineData(UsuariosPrueba.ServicioCatalogos)]
    public async Task Listar_ConCuentaDeServicio_Regresa403(string usuario)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync(Rutas.Medicos);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        Assert.Equal([MensajesError.SinPermiso], await ApiCliente.LeerErroresAsync(respuesta));
    }

    [Theory]
    [InlineData(Rutas.Medicos)]
    public async Task Listar_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }
}
