using System.Globalization;
using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class CerrarConsultaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoCierre;
    private const string Plan = "Dieta, ejercicio y control en 30 días";
    private const string Abierta = "Abierta · EnConsulta";

    /// <summary>En los resultados esperados, el folio de la nota de la consulta.</summary>
    private const string Folio = "{folio}";

    /// <summary>
    /// CU-19 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La consulta se
    /// indica por la hora de su cita (<see cref="CierrePrueba"/>), o es la de otro médico. La página
    /// muestra al paciente si la consulta está en la agenda de hoy. Al cerrar regresa a la agenda con
    /// el folio que dio Expediente Clínico; al final se revisa la consulta: los rechazos no la cierran.
    /// </summary>
    [Theory]
    [InlineData(Medico, CierrePrueba.Completa, Plan, "2027-01-10", "Paciente del cierre · 08:00 a 08:30 · Consultorio 9", RutasWeb.Agenda,
        CerrarModel.ConsultaCerrada,
        "Cerrada · " + Plan + " · 2027-01-10 · EXP-" + Folio + " · 2026-12-10T15:00:00Z · Atendida")]
    [InlineData(Medico, CierrePrueba.SinPrincipal, Plan, "", "Paciente del cierre · 08:30 a 09:00 · Consultorio 9", RutasWeb.CerrarConsulta,
        MensajesError.SinDiagnosticoPrincipal, Abierta)]
    [InlineData(Medico, CierrePrueba.SinPrincipal, "", "", "Paciente del cierre · 08:30 a 09:00 · Consultorio 9", RutasWeb.CerrarConsulta,
        "Captura el plan de manejo.", Abierta)]
    [InlineData(Medico, CierrePrueba.SinExpediente, Plan, "2026-12-10", "Paciente del cierre · 09:30 a 10:00 · Consultorio 9", RutasWeb.CerrarConsulta,
        MensajesError.SeguimientoNoFuturo, Abierta)]
    [InlineData(Medico, CierrePrueba.ConError, Plan, "", "Paciente del cierre · 10:30 a 11:00 · Consultorio 9", RutasWeb.CerrarConsulta,
        MensajesError.ExpedienteNoDisponible, Abierta)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, Plan, "", "", RutasWeb.CerrarConsulta, MensajesError.ConsultaDeOtroMedico, Abierta)]
    public async Task CerrarConsulta(
        string usuario,
        string consulta,
        string planManejo,
        string fechaSeguimiento,
        string paciente,
        string pagina,
        string mensajes,
        string guardada)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDelCierre, consulta);
        var folio = await ConsultasPrueba.FolioNotaAsync(fabrica.CadenaConexion, claveConsulta);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (formulario, respuesta) = await cliente.CerrarConsultaAsync(claveConsulta, new()
        {
            ["Entrada.PlanManejo"] = planManejo,
            ["Entrada.FechaSeguimiento"] = fechaSeguimiento,
        });
        using var _ = formulario;
        using var __ = respuesta;

        Assert.Equal(paciente, ClienteWeb.Datos(await formulario.Content.ReadAsStringAsync()));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(pagina, respuesta.RequestMessage!.RequestUri!.AbsolutePath);
        // La confirmación lleva el folio que dio Expediente; los demás mensajes no tienen dónde ponerlo.
        Assert.Equal(
            string.Format(CultureInfo.InvariantCulture, mensajes, ExpedienteFalso.PrefijoFolio + folio),
            ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(guardada.Replace(Folio, folio), await ConsultasPrueba.CierreAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Cerrar consultas es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebCierre, RutasWeb.CerrarConsulta)]
    public async Task CerrarConsulta_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Medico, Plan)]
    public async Task CerrarConsulta_SinTokenAntifalsificacion_Regresa400(string usuario, string planManejo)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.CerrarConsulta, new Dictionary<string, string>
        {
            ["ClaveConsulta"] = Guid.NewGuid().ToString(),
            ["Entrada.PlanManejo"] = planManejo,
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
