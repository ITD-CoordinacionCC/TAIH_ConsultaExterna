using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class HorariosControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Jefe = UsuariosPrueba.JefeHorarios;

    /// <summary>
    /// CU-01 · Programar horario de atención. El reloj marca el 2026-12-10 a las 09:00 en Durango y el
    /// médico ocupado ya atiende el 2026-12-15 de 08:00 a 12:00 en el Consultorio 9. Los rechazos no
    /// guardan ningún espacio.
    /// </summary>
    [Theory]
    [InlineData(Jefe, "Elena Campos Ruiz|Consultorio 1|2026-12-11|08:00|12:00|20", HttpStatusCode.Created,
        "Elena Campos Ruiz · Consultorio 1 · 08:00:00-12:00:00 · 12 espacios")]
    [InlineData(Jefe, "Raúl Ortiz Vega|Consultorio 9|2026-12-15|12:00|14:00|60", HttpStatusCode.Created,
        "Raúl Ortiz Vega · Consultorio 9 · 12:00:00-14:00:00 · 2 espacios")]
    [InlineData(Jefe, "Elena Campos Ruiz|Consultorio 1|2026-12-10|08:00|09:00|20", HttpStatusCode.BadRequest,
        MensajesError.HorarioPasado)]
    [InlineData(Jefe, "Elena Campos Ruiz|Consultorio 1|2026-12-12|10:00|09:00|20", HttpStatusCode.BadRequest,
        MensajesError.HoraFinNoPosterior)]
    [InlineData(Jefe, "Elena Campos Ruiz|Consultorio 1|2026-12-12|08:00|09:00|25", HttpStatusCode.BadRequest,
        MensajesError.DuracionNoDivide)]
    [InlineData(Jefe, "Elena Campos Ruiz|Consultorio 1|2026-12-12|08:00|09:00|0", HttpStatusCode.BadRequest,
        "El campo duracionMinutos debe estar entre 1 y 1440.")]
    [InlineData(Jefe, "Médico inexistente|Consultorio 1|2026-12-12|08:00|09:00|20", HttpStatusCode.NotFound,
        MensajesError.MedicoNoEncontrado)]
    [InlineData(Jefe, "Elena Campos Ruiz|Consultorio inexistente|2026-12-12|08:00|09:00|20", HttpStatusCode.NotFound,
        MensajesError.ConsultorioNoEncontrado)]
    [InlineData(Jefe, "Raúl Ortiz Vega|Consultorio 2|2026-12-15|10:00|11:00|30", HttpStatusCode.Conflict,
        MensajesError.MedicoConTraslape)]
    [InlineData(Jefe, "Sofía Lara Paz|Consultorio 9|2026-12-15|11:00|13:00|30", HttpStatusCode.Conflict,
        MensajesError.ConsultorioConTraslape)]
    [InlineData(UsuariosPrueba.MedicoHorarios, "Elena Campos Ruiz|Consultorio 1|2026-12-12|08:00|09:00|20",
        HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ProgramarHorario(string usuario, string horario, HttpStatusCode codigo, string resultado)
    {
        var solicitud = SolicitudHorario.Desde(horario);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);
        var medicos = await cliente.CatalogoAsync(Rutas.Medicos);
        var consultorios = await cliente.CatalogoAsync(Rutas.Consultorios);
        var antes = await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, solicitud.Fecha);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Horarios, solicitud.Cuerpo(medicos, consultorios));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        var (resumen, espacios) = SolicitudHorario.Resumir(json);
        Assert.Equal(resultado, resumen);
        Assert.Equal(antes + espacios, await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, solicitud.Fecha));
    }

    [Theory]
    [InlineData(Rutas.Horarios)]
    public async Task ProgramarHorario_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).PostJsonAsync(ruta, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }
}
