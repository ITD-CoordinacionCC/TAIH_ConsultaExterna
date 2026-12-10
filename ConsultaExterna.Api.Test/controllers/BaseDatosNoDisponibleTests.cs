using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class BaseDatosNoDisponibleTests(FabricaApiSinBaseDatos fabrica) : IClassFixture<FabricaApiSinBaseDatos>
{
    private readonly ApiCliente cliente = new(fabrica.CreateClient());

    [Theory]
    [InlineData(UsuariosPrueba.MedicoSinBaseDatos)]
    public async Task GenerarToken_SinBaseDatos_Regresa500ConFormatoDeErrores(string usuario)
    {
        using var respuesta = await cliente.PostJsonAsync(Rutas.Token, new { usuario, contrasena = UsuariosPrueba.Contrasena });

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
    }

    [Theory]
    [InlineData(Rutas.Salud)]
    public async Task Salud_SinBaseDatos_RegresaNoDisponible(string ruta)
    {
        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
    }
}
