using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class CitasRollbackTests(FabricaApiConFalla fabrica) : IClassFixture<FabricaApiConFalla>
{
    /// <summary>La cita se guarda y el repositorio falla al ocupar el espacio: no queda la cita y el espacio sigue libre.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionRollbackCita, PacientesPrueba.ClaveVigente, UsuariosPrueba.MedicoCitas + "|2026-12-11|09:30")]
    public async Task AgendarCita_SiFallaAMitadDelGuardado_ElEspacioSigueLibre(string usuario, string paciente, string espacio)
    {
        var solicitud = new SolicitudCita(paciente, espacio, "Control");
        var claveEspacio = await solicitud.ClaveEspacioAsync(fabrica.CadenaConexion);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Citas, solicitud.Cuerpo(claveEspacio));

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal("0 citas · libre", await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, claveEspacio!.Value));
    }
}
