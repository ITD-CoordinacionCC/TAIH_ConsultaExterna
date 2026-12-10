using System.Net;
using System.Text.Encodings.Web;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ProgramarHorarioTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Jefe = UsuariosPrueba.JefeWebHorarios;

    /// <summary>
    /// CU-01 desde la página. El reloj marca el 2026-12-10 a las 09:00 en Durango y el médico ocupado
    /// ya atiende el 2026-12-15 de 08:00 a 12:00. Los rechazos muestran el error y no guardan espacios.
    /// </summary>
    [Theory]
    [InlineData(Jefe, "Marta Solís Gil|Consultorio 2|2026-12-11|08:00|12:00|20",
        "Horario programado: Marta Solís Gil en Consultorio 2, el 11/12/2026 de 08:00 a 12:00. " +
        "Se generaron 12 espacios de 20 minutos.", 12)]
    [InlineData(Jefe, "Marta Solís Gil|Consultorio 2|2026-12-10|08:00|09:00|20",
        "La fecha y la hora de inicio ya pasaron.", 0)]
    [InlineData(Jefe, "Raúl Ortiz Vega|Consultorio 3|2026-12-15|09:00|10:00|30",
        "El médico ya tiene un horario que se traslapa con el solicitado.", 0)]
    [InlineData(Jefe, "Médico inexistente|Consultorio 2|2026-12-12|08:00|09:00|20", "El médico no existe.", 0)]
    [InlineData(Jefe, "Marta Solís Gil|Consultorio 2|2026-12-12|08:00|09:00|0",
        "La duración debe estar entre 1 y 1440 minutos.", 0)]
    public async Task ProgramarHorario(string usuario, string horario, string resultado, int espacios)
    {
        var solicitud = SolicitudHorario.Desde(horario);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);
        var antes = await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, solicitud.Fecha);

        using var respuesta = await cliente.ProgramarHorarioAsync(solicitud);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Contains(HtmlEncoder.Default.Encode(resultado), await respuesta.Content.ReadAsStringAsync());
        Assert.Equal(antes + espacios, await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, solicitud.Fecha));
    }

    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebHorarios)]
    public async Task ProgramarHorario_SinRolDeJefe_Regresa403(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(RutasWeb.ProgramarHorario);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Jefe)]
    public async Task ProgramarHorario_SinTokenAntifalsificacion_Regresa400(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.ProgramarHorario, new Dictionary<string, string>
        {
            ["Entrada.DuracionMinutos"] = "20",
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
