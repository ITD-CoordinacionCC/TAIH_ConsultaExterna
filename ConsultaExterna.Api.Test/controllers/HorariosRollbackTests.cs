using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class HorariosRollbackTests(FabricaApiConFalla fabrica) : IClassFixture<FabricaApiConFalla>
{
    /// <summary>El repositorio guarda el horario y el primer espacio, y falla en el segundo.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.JefeRollback, "Inés Vidal Ríos|Consultorio 5|2026-12-20|08:00|09:00|30")]
    public async Task ProgramarHorario_SiFallaAMitadDelGuardado_NoQuedaNiElHorarioNiSusEspacios(string usuario, string horario)
    {
        var solicitud = SolicitudHorario.Desde(horario);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);
        var medicos = await cliente.CatalogoAsync(Rutas.Medicos);
        var consultorios = await cliente.CatalogoAsync(Rutas.Consultorios);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Horarios, solicitud.Cuerpo(medicos, consultorios));

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal(0, await ConsultasPrueba.ContarHorariosAsync(fabrica.CadenaConexion, solicitud.Fecha));
        Assert.Equal(0, await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, solicitud.Fecha));
    }
}
