using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class RegistrarAccionPreventivaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medica = UsuariosPrueba.MedicoPreventivas;
    private const string Glucosa = "Glucosa capilar";
    private const string Sin = "sin acciones";

    /// <summary>
    /// CU-12 desde la página. La médica de las acciones preventivas tiene hoy consultas abiertas a las
    /// 08:00, 08:30 y 09:30 y una cerrada a las 09:00; la consulta se indica por la hora de su cita, o
    /// es la de otro médico. La página muestra al paciente si la consulta está en la agenda de hoy, y
    /// después de cada registro muestra la confirmación. Al final se revisan las acciones de la
    /// consulta: los rechazos no guardan nada.
    /// </summary>
    [Theory]
    [InlineData(Medica, "08:00", EntradaAccionPreventiva.Deteccion, Glucosa, "98 mg/dL", "Elsa Fierro Vega · 08:00 a 08:30 · Consultorio 8",
        AccionPreventivaModel.AccionRegistrada, "Deteccion · " + Glucosa + " · 98 mg/dL")]
    [InlineData(Medica, "08:30", EntradaAccionPreventiva.Deteccion, Glucosa, "", "Fausto Gil Ochoa · 08:30 a 09:00 · Consultorio 8",
        MensajesError.DeteccionSinResultado, Sin)]
    [InlineData(Medica, "08:30", EntradaAccionPreventiva.Vacunacion, "", "", "Fausto Gil Ochoa · 08:30 a 09:00 · Consultorio 8",
        "Captura la descripción de la acción.", Sin)]
    [InlineData(Medica, "09:00", EntradaAccionPreventiva.Orientacion, Glucosa, "", "Gloria Haro Pinto · 09:00 a 09:30 · Consultorio 8",
        MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medica, ClavesConsulta.DeOtroMedico, EntradaAccionPreventiva.Orientacion, Glucosa, "", "",
        MensajesError.ConsultaDeOtroMedico, Sin)]
    public async Task RegistrarAccionPreventiva(
        string usuario,
        string consulta,
        string tipo,
        string descripcion,
        string resultado,
        string paciente,
        string mensajes,
        string guardadas)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicaPreventivas, consulta);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (pagina, respuesta) = await cliente.RegistrarAccionPreventivaAsync(claveConsulta, new()
        {
            ["Entrada.Tipo"] = tipo,
            ["Entrada.Descripcion"] = descripcion,
            ["Entrada.Resultado"] = resultado,
        });
        using var _ = respuesta;

        Assert.Equal(paciente, ClienteWeb.Datos(pagina));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(guardadas, await ConsultasPrueba.AccionesPreventivasAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Registrar acciones preventivas es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebPreventivas, RutasWeb.AccionPreventiva)]
    public async Task RegistrarAccionPreventiva_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Medica, EntradaAccionPreventiva.Orientacion)]
    public async Task RegistrarAccionPreventiva_SinTokenAntifalsificacion_Regresa400(string usuario, string tipo)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.AccionPreventiva, new Dictionary<string, string>
        {
            ["ClaveConsulta"] = Guid.NewGuid().ToString(),
            ["Entrada.Tipo"] = tipo,
            ["Entrada.Descripcion"] = Glucosa,
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
