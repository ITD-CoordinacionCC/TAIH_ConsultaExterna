using System.Globalization;
using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class IniciarConsultaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoConsultas;
    private const string Valida = "Abierta · PrimeraVez · Dolor de cabeza · 120/80 · 78 · 16 · 36.6 · 97 · 82.50 · 170";
    private const string FueraDeAgenda = "";

    /// <summary>
    /// CU-09 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). El médico de las
    /// consultas tiene hoy citas en espera a las 08:00, 10:00 y 10:30 y una agendada a las 09:00; la
    /// cita se indica por su hora, o vacía para una que no existe. La página muestra al paciente si la
    /// cita está en la agenda de hoy. La valoración válida tiene TA 120/80, FC 78, FR 16, 36.6 °C,
    /// 97 %, 82.5 kg y 170 cm, y cada caso cambia un campo (<c>campo=valor</c>). Al guardar, la página
    /// regresa a la agenda con la confirmación; al final se revisan la cita y su consulta: los
    /// rechazos no cambian la cita ni guardan consulta.
    /// </summary>
    [Theory]
    [InlineData(Medico, "08:00", "", "Nora Ibarra Cruz · 08:00 a 08:30 · Consultorio 5", RutasWeb.Agenda,
        IniciarModel.ConsultaIniciada, "EnConsulta · 2026-12-10T14:30:00Z", Valida)]
    [InlineData(Medico, "09:00", "", "Pía Rangel Sol · 09:00 a 09:30 · Consultorio 5", RutasWeb.IniciarConsulta,
        MensajesError.CitaNoEnEspera, "Agendada · sin llegada", "sin consulta")]
    [InlineData(Medico, "10:30", "FrecuenciaCardiaca=300", "Tomás Vela Rey · 10:30 a 11:00 · Consultorio 5", RutasWeb.IniciarConsulta,
        "La frecuencia cardiaca debe estar entre 20 y 250 lpm.", "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    [InlineData(Medico, "10:30", "TensionArterialDiastolica=130", "Tomás Vela Rey · 10:30 a 11:00 · Consultorio 5", RutasWeb.IniciarConsulta,
        MensajesError.DiastolicaNoMenor, "EnEspera · 2026-12-10T14:50:00Z", "sin consulta")]
    [InlineData(Medico, "10:00", "MotivoConsulta=", "Sofía Uribe Ley · 10:00 a 10:30 · Consultorio 5", RutasWeb.IniciarConsulta,
        "Captura el motivo de consulta.", "EnEspera · 2026-12-10T14:45:00Z", "sin consulta")]
    [InlineData(Medico, FueraDeAgenda, "", "", RutasWeb.IniciarConsulta, MensajesError.CitaNoEncontrada, "sin cita", "sin consulta")]
    public async Task IniciarConsulta(
        string usuario, string hora, string cambio, string paciente, string pagina, string mensajes, string estadoCita, string consulta)
    {
        var claveCita = await ClaveCitaAsync(hora);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (formulario, respuesta) = await cliente.IniciarConsultaAsync(claveCita, Campos(cambio));
        using var _ = formulario;
        using var __ = respuesta;

        Assert.Equal(paciente, ClienteWeb.Datos(await formulario.Content.ReadAsStringAsync()));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(pagina, respuesta.RequestMessage!.RequestUri!.AbsolutePath);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(estadoCita, await ConsultasPrueba.EstadoCitaAsync(fabrica.CadenaConexion, claveCita));
        Assert.Equal(consulta, await ConsultasPrueba.ConsultaDeCitaAsync(fabrica.CadenaConexion, claveCita));
    }

    /// <summary>Iniciar consultas es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebConsultas, RutasWeb.IniciarConsulta)]
    public async Task IniciarConsulta_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Medico)]
    public async Task IniciarConsulta_SinTokenAntifalsificacion_Regresa400(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);
        var campos = Campos(string.Empty);
        campos["ClaveCita"] = Guid.NewGuid().ToString();

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.IniciarConsulta, campos);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    /// <summary>Los campos de la valoración válida, con el cambio <c>campo=valor</c> si se indica.</summary>
    private static Dictionary<string, string> Campos(string cambio)
    {
        var campos = new Dictionary<string, string>
        {
            ["Entrada.TipoConsulta"] = EntradaConsulta.PrimeraVez,
            ["Entrada.MotivoConsulta"] = "Dolor de cabeza",
            ["Entrada.PadecimientoActual"] = "Cefalea de tres días",
            ["Entrada.TensionArterialSistolica"] = "120",
            ["Entrada.TensionArterialDiastolica"] = "80",
            ["Entrada.FrecuenciaCardiaca"] = "78",
            ["Entrada.FrecuenciaRespiratoria"] = "16",
            ["Entrada.Temperatura"] = "36.6",
            ["Entrada.SaturacionOxigeno"] = "97",
            ["Entrada.PesoKg"] = "82.5",
            ["Entrada.TallaCm"] = "170",
            ["Entrada.ExploracionFisica"] = "Sin datos de alarma",
        };
        if (cambio.Length > 0)
        {
            var (campo, valor) = (cambio.Split('=')[0], cambio.Split('=')[1]);
            campos[$"Entrada.{campo}"] = valor;
        }

        return campos;
    }

    /// <summary>La clave de la cita de hoy del médico de las consultas a esa hora, o una nueva si no se indica.</summary>
    private async Task<Guid> ClaveCitaAsync(string hora)
    {
        if (hora == FueraDeAgenda)
        {
            return Guid.NewGuid();
        }

        var espacio = await ConsultasPrueba.ClaveEspacioAsync(
            fabrica.CadenaConexion, UsuariosPrueba.MedicoConsulta, HorariosPrueba.FechaDisponibilidad,
            TimeOnly.Parse(hora, CultureInfo.InvariantCulture));
        return await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacio);
    }
}
