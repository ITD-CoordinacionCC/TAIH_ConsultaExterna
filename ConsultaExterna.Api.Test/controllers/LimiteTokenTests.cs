using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class LimiteTokenTests(FabricaApiLimiteToken fabrica) : IClassFixture<FabricaApiLimiteToken>
{
    [Theory]
    [InlineData(UsuariosPrueba.JefeLimite, FabricaApiLimiteToken.PermisosToken)]
    public async Task GenerarToken_AlSuperarElLimite_Regresa429(string usuario, int permitidas)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        var cuerpo = new { usuario, contrasena = UsuariosPrueba.Contrasena };
        for (var intento = 0; intento < permitidas; intento++)
        {
            using var aceptada = await cliente.PostJsonAsync(Rutas.Token, cuerpo);
            Assert.Equal(HttpStatusCode.OK, aceptada.StatusCode);
        }

        using var rechazada = await cliente.PostJsonAsync(Rutas.Token, cuerpo);

        Assert.Equal(HttpStatusCode.TooManyRequests, rechazada.StatusCode);
        Assert.NotNull(rechazada.Headers.RetryAfter);
        Assert.Equal([MensajesError.LimiteExcedido], await ApiCliente.LeerErroresAsync(rechazada));
    }
}
