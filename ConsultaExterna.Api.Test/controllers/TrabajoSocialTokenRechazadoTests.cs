using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class TrabajoSocialTokenRechazadoTests(FabricaApiOtraLlave fabrica) : IClassFixture<FabricaApiOtraLlave>
{
    /// <summary>
    /// Firmado con una llave que no es la común, el token de servicio no vale en Trabajo Social:
    /// responde 401 y la búsqueda responde 503.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionTokenRechazadoTrabajoSocial, PacientesPrueba.CurpVigente)]
    public async Task BuscarPaciente_TokenRechazadoPorTrabajoSocial_Regresa503(string usuario, string curp)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync($"{Rutas.Pacientes}?curp={curp}");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal([MensajesError.TrabajoSocialNoDisponible], await ApiCliente.LeerErroresAsync(respuesta));
    }
}
