using System.Net;
using System.Text;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class AuthControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private readonly ApiCliente cliente = new(fabrica.CreateClient());

    [Theory]
    [InlineData(UsuariosPrueba.MedicoToken, "MEDICO", "Medico", UsuariosPrueba.NombreMedicoToken)]
    [InlineData(UsuariosPrueba.ServicioToken, "SERVICIO_EXTERNO", "ServicioExterno", UsuariosPrueba.NombreServicioToken)]
    public async Task GenerarToken_ConCredencialesValidas_RegresaTokenFirmado(
        string usuario, string rol, string rolEnToken, string nombre)
    {
        using var respuesta = await cliente.PostJsonAsync(Rutas.Token, new { usuario, contrasena = UsuariosPrueba.Contrasena });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(TiposRecurso.Token, json.RootElement.GetProperty("data").GetProperty("type").GetString());
        var atributos = ApiCliente.Atributos(json);
        Assert.Equal(rol, atributos.GetProperty("rol").GetString());
        Assert.Equal(nombre, atributos.GetProperty("nombre").GetString());
        Assert.Equal("2026-12-10T16:00:00Z", atributos.GetProperty("expiraEn").GetString());

        var validacion = await new JsonWebTokenHandler().ValidateTokenAsync(
            atributos.GetProperty("token").GetString(),
            new TokenValidationParameters
            {
                ValidIssuer = FabricaApi.Emisor,
                ValidAudience = FabricaApi.Audiencia,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(FabricaApi.LlaveFirma)),
                ValidateLifetime = false,
            });
        Assert.True(validacion.IsValid);
        Assert.Equal(rolEnToken, validacion.Claims[ClaimsToken.Rol]);
    }

    [Theory]
    [InlineData(UsuariosPrueba.RecepcionIncorrecta, UsuariosPrueba.ContrasenaIncorrecta)]
    [InlineData(UsuariosPrueba.NoExiste, UsuariosPrueba.Contrasena)]
    public async Task GenerarToken_ConCredencialesInvalidas_Regresa401(string usuario, string contrasena)
    {
        using var respuesta = await cliente.PostJsonAsync(Rutas.Token, new { usuario, contrasena });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.CredencialesInvalidas], await ApiCliente.LeerErroresAsync(respuesta));
    }

    [Theory]
    [InlineData("", UsuariosPrueba.Contrasena, "El campo usuario es obligatorio.")]
    [InlineData(UsuariosPrueba.MedicoToken, "", "El campo contrasena es obligatorio.")]
    public async Task GenerarToken_SinDatos_Regresa400(string usuario, string contrasena, string error)
    {
        using var respuesta = await cliente.PostJsonAsync(Rutas.Token, new { usuario, contrasena });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal([error], await ApiCliente.LeerErroresAsync(respuesta));
    }
}
