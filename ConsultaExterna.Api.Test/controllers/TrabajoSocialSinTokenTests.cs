using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class TrabajoSocialSinTokenTests(FabricaApiSinTokenTrabajoSocial fabrica) : IClassFixture<FabricaApiSinTokenTrabajoSocial>
{
    /// <summary>
    /// Sin token configurado, la solicitud a Trabajo Social no lleva <c>Authorization</c>. Si Trabajo
    /// Social exige token, la rechaza y la búsqueda responde 503.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionSinTokenTrabajoSocial, PacientesPrueba.CurpVigente)]
    public async Task BuscarPaciente_SinTokenDeTrabajoSocial_Regresa503(string usuario, string curp)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync($"{Rutas.Pacientes}?curp={curp}");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal([MensajesError.TrabajoSocialNoDisponible], await ApiCliente.LeerErroresAsync(respuesta));
    }
}
