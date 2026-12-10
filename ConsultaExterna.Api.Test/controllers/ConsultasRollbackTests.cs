using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class ConsultasRollbackTests(FabricaApiConFalla fabrica) : IClassFixture<FabricaApiConFalla>
{
    /// <summary>La consulta se guarda y el repositorio falla al pasar la cita a EnConsulta: no queda la consulta y la cita sigue en espera.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.MedicoConsultas, "10:00")]
    public async Task IniciarConsulta_SiFallaAMitadDelGuardado_LaCitaSigueEnEspera(string usuario, string hora)
    {
        var claveCita = await ConsultasControllerTests.ClaveCitaAsync(fabrica.CadenaConexion, hora);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Consultas, SolicitudConsulta.Cuerpo(claveCita, SolicitudConsulta.Valida));

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal("EnEspera · 2026-12-10T14:45:00Z", await ConsultasPrueba.EstadoCitaAsync(fabrica.CadenaConexion, claveCita));
        Assert.Equal("sin consulta", await ConsultasPrueba.ConsultaDeCitaAsync(fabrica.CadenaConexion, claveCita));
    }
}
