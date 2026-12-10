using System.Globalization;
using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class AgendarCitaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Recepcion = UsuariosPrueba.RecepcionWebCitas;
    private const string Interna = "Medicina Interna";
    private const string Fecha = "2026-12-11";
    private const string SinEspacios = "2026-12-31";

    /// <summary>
    /// CU-04 desde la página. Se busca al paciente y los espacios libres de Medicina Interna. El
    /// 2026-12-11 el médico de las citas atiende de 08:00 a 12:00 y su espacio de 08:30 ya está
    /// ocupado; el 2026-12-31 no hay espacios. Un espacio vacío no se elige. Sin paciente o sin
    /// espacios la página no ofrece el formulario y solo se revisa la búsqueda. Al final se revisa el espacio: los rechazos no guardan ninguna cita ni lo ocupan.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, PacientesPrueba.CurpVigente, Fecha, "09:00", "Dolor de cabeza",
        "Cita agendada el 11/12/2026 de 09:00 a 09:30 con Diego Salas Rey en Consultorio 10.", "1 citas · ocupado")]
    [InlineData(Recepcion, " loxa750315mdgpxn04 ", Fecha, "09:30", "Revisión", MensajesError.PacienteSinVigencia, "0 citas · libre")]
    [InlineData(Recepcion, PacientesPrueba.CurpVigente, Fecha, "08:30", "Revisión", MensajesError.EspacioOcupado, "0 citas · ocupado")]
    [InlineData(Recepcion, PacientesPrueba.CurpVigente, Fecha, "09:30", "", "Captura el motivo.", "0 citas · libre")]
    [InlineData(Recepcion, PacientesPrueba.CurpVigente, Fecha, "09:30", "#201", "El motivo admite como máximo 200 caracteres.", "0 citas · libre")]
    [InlineData(Recepcion, PacientesPrueba.CurpVigente, Fecha, "", "Revisión", "Elige el espacio.", "")]
    [InlineData(Recepcion, PacientesPrueba.CurpVigente, SinEspacios, "", "Revisión",
        "No hay espacios libres para esa especialidad y fecha.", "")]
    [InlineData(Recepcion, PacientesPrueba.CurpDesconocida, Fecha, "09:30", "Revisión", MensajesError.PacienteNoEncontrado, "0 citas · libre")]
    public async Task AgendarCita(
        string usuario, string curp, string dia, string hora, string motivo, string mensajes, string estadoEspacio)
    {
        var fecha = DateOnly.Parse(dia, CultureInfo.InvariantCulture);
        var solicitud = new SolicitudAgenda(curp, Interna, fecha, motivo);
        Guid? claveEspacio = hora.Length == 0
            ? null
            : await ConsultasPrueba.ClaveEspacioAsync(
                fabrica.CadenaConexion, UsuariosPrueba.MedicoCitas, fecha, TimeOnly.Parse(hora, CultureInfo.InvariantCulture));
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.AgendarCitaAsync(solicitud, claveEspacio);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(estadoEspacio, claveEspacio is { } clave
            ? await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, clave)
            : string.Empty);
    }

    /// <summary>Agendar citas es solo de recepción.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.JefeWebCitas, RutasWeb.AgendarCita)]
    public async Task AgendarCita_SinRolDeRecepcion_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Recepcion)]
    public async Task AgendarCita_SinTokenAntifalsificacion_Regresa400(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.AgendarCita, new Dictionary<string, string>
        {
            ["Entrada.Motivo"] = "Revisión",
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
