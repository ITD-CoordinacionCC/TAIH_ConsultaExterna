using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class RegistrarNotaEvolucionTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medica = UsuariosPrueba.MedicoNotas;
    private const string Evolucion = "Glucosa en ayuno mayor a la meta";
    private const string Ajuste = "Se aumenta la dosis de metformina";
    private const string Sin = "sin nota";

    /// <summary>
    /// CU-11 desde la página. La médica de las notas tiene hoy consultas abiertas subsecuentes a las
    /// 08:00 (sin nota) y 09:30 (con nota), una abierta de primera vez a las 08:30 y una cerrada a las
    /// 09:00; la consulta se indica por la hora de su cita, o es la de otro médico, y la respuesta al
    /// tratamiento llega en los datos. La página muestra
    /// al paciente si la consulta está en la agenda de hoy. Al guardar regresa a la agenda con la
    /// confirmación; al final se revisa la nota de la consulta: los rechazos no guardan nada.
    /// </summary>
    [Theory]
    [InlineData(Medica, "08:00", Evolucion, EntradaNotaEvolucion.SinCambios, "Abel Guzmán Ríos · 08:00 a 08:30 · Consultorio 1", RutasWeb.Agenda,
        NotaEvolucionModel.NotaRegistrada, "SinCambios · " + Evolucion + " · " + Ajuste)]
    [InlineData(Medica, "08:30", Evolucion, EntradaNotaEvolucion.Mejoria, "Berta Haro Luna · 08:30 a 09:00 · Consultorio 1", RutasWeb.NotaEvolucion,
        MensajesError.ConsultaNoSubsecuente, Sin)]
    [InlineData(Medica, "09:30", Evolucion, EntradaNotaEvolucion.Empeoramiento, "Diana Juárez Nieto · 09:30 a 10:00 · Consultorio 1", RutasWeb.NotaEvolucion,
        MensajesError.NotaEvolucionDuplicada, "Mejoria · Glucosa estable · Sin ajuste")]
    [InlineData(Medica, "09:00", Evolucion, EntradaNotaEvolucion.Mejoria, "César Islas Mora · 09:00 a 09:30 · Consultorio 1", RutasWeb.NotaEvolucion,
        MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medica, "08:30", "", EntradaNotaEvolucion.Mejoria, "Berta Haro Luna · 08:30 a 09:00 · Consultorio 1", RutasWeb.NotaEvolucion,
        "Captura la evolución del paciente.", Sin)]
    [InlineData(Medica, ClavesConsulta.DeOtroMedico, Evolucion, EntradaNotaEvolucion.Mejoria, "", RutasWeb.NotaEvolucion, MensajesError.ConsultaDeOtroMedico, Sin)]
    public async Task RegistrarNotaEvolucion(
        string usuario,
        string consulta,
        string evolucion,
        string respuestaTratamiento,
        string paciente,
        string pagina,
        string mensajes,
        string guardada)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicaNotas, consulta);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (formulario, respuesta) = await cliente.RegistrarNotaEvolucionAsync(claveConsulta, new()
        {
            ["Entrada.Evolucion"] = evolucion,
            ["Entrada.RespuestaTratamiento"] = respuestaTratamiento,
            ["Entrada.AjusteTratamiento"] = Ajuste,
        });
        using var _ = formulario;
        using var __ = respuesta;

        Assert.Equal(paciente, ClienteWeb.Datos(await formulario.Content.ReadAsStringAsync()));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(pagina, respuesta.RequestMessage!.RequestUri!.AbsolutePath);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(guardada, await ConsultasPrueba.NotaEvolucionAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Registrar notas de evolución es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebNotas, RutasWeb.NotaEvolucion)]
    public async Task RegistrarNotaEvolucion_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Medica, EntradaNotaEvolucion.Mejoria)]
    public async Task RegistrarNotaEvolucion_SinTokenAntifalsificacion_Regresa400(string usuario, string respuestaTratamiento)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.NotaEvolucion, new Dictionary<string, string>
        {
            ["ClaveConsulta"] = Guid.NewGuid().ToString(),
            ["Entrada.Evolucion"] = Evolucion,
            ["Entrada.RespuestaTratamiento"] = respuestaTratamiento,
            ["Entrada.AjusteTratamiento"] = Ajuste,
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
