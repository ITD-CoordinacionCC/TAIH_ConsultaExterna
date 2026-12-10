using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using Diagnosticos = ConsultaExterna.Api.Test.controllers.DiagnosticosControllerTests;

namespace ConsultaExterna.Web.Test.pages;

public sealed class RegistrarDiagnosticoTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoDiagnosticos;
    private const string ConPrincipal = "E11.9 · Principal · Definitivo · -";
    private const string Sin = "sin diagnósticos";

    /// <summary>
    /// CU-10 desde la página. El médico de los diagnósticos tiene hoy consultas abiertas a las 08:00
    /// (sin diagnósticos) y 08:30 (con E11.9 principal) y una cerrada a las 09:00; la consulta se
    /// indica por la hora de su cita, o es la de otro médico o una que no existe. La página muestra al
    /// paciente si la consulta está en la agenda de hoy (la de otro médico no lo está) y elige el
    /// código de la lista del catálogo.
    /// Al final se revisan los diagnósticos de la consulta: los rechazos no guardan nada.
    /// </summary>
    [Theory]
    [InlineData(Medico, "08:00", "E11.9", EntradaDiagnostico.Principal, "Control de glucosa", "Uriel Arce Pino · 08:00 a 08:30 · Consultorio 2",
        DiagnosticoModel.DiagnosticoRegistrado + "E11.9 · Diabetes mellitus tipo 2 sin complicaciones",
        "E11.9 · Principal · Definitivo · Control de glucosa")]
    [InlineData(Medico, "08:30", "I10", EntradaDiagnostico.Principal, "", "Vera Blanco Ruiz · 08:30 a 09:00 · Consultorio 2",
        MensajesError.PrincipalDuplicado, ConPrincipal)]
    [InlineData(Medico, "08:30", "E11.9", EntradaDiagnostico.Secundario, "", "Vera Blanco Ruiz · 08:30 a 09:00 · Consultorio 2",
        MensajesError.DiagnosticoDuplicado, ConPrincipal)]
    [InlineData(Medico, "08:30", "", EntradaDiagnostico.Secundario, "", "Vera Blanco Ruiz · 08:30 a 09:00 · Consultorio 2",
        "Elige el diagnóstico.", ConPrincipal)]
    [InlineData(Medico, "09:00", "I10", EntradaDiagnostico.Principal, "", "Walter Cano Gil · 09:00 a 09:30 · Consultorio 2",
        MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medico, Diagnosticos.DeOtroMedico, "I10", EntradaDiagnostico.Principal, "", "", MensajesError.ConsultaDeOtroMedico, Sin)]
    public async Task RegistrarDiagnostico(
        string usuario, string consulta, string codigo, string tipo, string observaciones, string paciente, string mensajes, string guardados)
    {
        var claveConsulta = await Diagnosticos.ClaveConsultaAsync(fabrica.CadenaConexion, consulta);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (pagina, respuesta) = await cliente.RegistrarDiagnosticoAsync(claveConsulta, new()
        {
            ["Entrada.CodigoCie10"] = codigo,
            ["Entrada.Tipo"] = tipo,
            ["Entrada.Certeza"] = EntradaDiagnostico.Definitivo,
            ["Entrada.Observaciones"] = observaciones,
        });
        using var _ = respuesta;

        Assert.Equal(paciente, ClienteWeb.Datos(pagina));
        Assert.Contains("<option value=\"E11.9\">E11.9 · Diabetes mellitus tipo 2 sin complicaciones</option>", WebUtility.HtmlDecode(pagina));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(guardados, await ConsultasPrueba.DiagnosticosAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Registrar diagnósticos es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebDiagnosticos, RutasWeb.RegistrarDiagnostico)]
    public async Task RegistrarDiagnostico_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Medico)]
    public async Task RegistrarDiagnostico_SinTokenAntifalsificacion_Regresa400(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.RegistrarDiagnostico, new Dictionary<string, string>
        {
            ["ClaveConsulta"] = Guid.NewGuid().ToString(),
            ["Entrada.CodigoCie10"] = "I10",
            ["Entrada.Tipo"] = EntradaDiagnostico.Secundario,
            ["Entrada.Certeza"] = EntradaDiagnostico.Definitivo,
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
