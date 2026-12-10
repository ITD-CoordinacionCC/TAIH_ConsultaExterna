using System.Globalization;
using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ReprogramarCitaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Recepcion = UsuariosPrueba.RecepcionWebReprogramar;
    private const string ConCitas = PacientesPrueba.CurpConCitas;
    private const string Fecha = "2026-12-14";
    private const string SinEspacios = "2026-12-31";

    /// <summary>
    /// CU-05 desde la página. Se busca a la paciente con citas y los espacios libres de Medicina
    /// Interna. El 2026-12-14 la médica de las reprogramaciones tiene ocupados los espacios de 08:00,
    /// 08:30 y 09:00, y libre el de 10:00; el 2026-12-31 no hay espacios. La cita se indica por la hora
    /// de su espacio, y una hora vacía no se elige. Sin paciente, sin citas o sin espacios la página no
    /// ofrece el formulario y solo se revisa la búsqueda. Al final se revisan el espacio de la cita y el
    /// nuevo: los rechazos no cambian nada.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, ConCitas, Fecha, "08:00", "10:00",
        "Cita reprogramada al 14/12/2026 de 10:00 a 10:30 con Elena Vargas Ruiz en Consultorio 8.",
        "0 citas · libre → 1 citas · ocupado")]
    [InlineData(Recepcion, ConCitas, Fecha, "08:30", "09:00", MensajesError.EspacioOcupado, "1 citas · ocupado → 1 citas · ocupado")]
    [InlineData(Recepcion, ConCitas, Fecha, "", "11:30", "Elige la cita.", "0 citas · libre")]
    [InlineData(Recepcion, ConCitas, Fecha, "08:30", "", "Elige el espacio.", "1 citas · ocupado")]
    [InlineData(Recepcion, ConCitas, SinEspacios, "", "", "No hay espacios libres para esa especialidad y fecha.", "")]
    [InlineData(Recepcion, PacientesPrueba.CurpSinVigencia, Fecha, "", "", "El paciente no tiene citas agendadas.", "")]
    [InlineData(Recepcion, PacientesPrueba.CurpDesconocida, Fecha, "", "", MensajesError.PacienteNoEncontrado, "")]
    public async Task ReprogramarCita(
        string usuario, string curp, string dia, string cita, string espacio, string mensajes, string estadoEspacios)
    {
        var espacioActual = await EspacioAsync(cita);
        var claveCita = espacioActual is { } actual ? await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, actual) : (Guid?)null;
        var espacioNuevo = await EspacioAsync(espacio);
        var solicitud = new SolicitudAgenda(curp, "Medicina Interna", DateOnly.Parse(dia, CultureInfo.InvariantCulture), string.Empty);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.ReprogramarCitaAsync(solicitud, claveCita, espacioNuevo);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(mensajes, ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(estadoEspacios, await EstadoEspaciosAsync(espacioActual, espacioNuevo));
    }

    /// <summary>Reprogramar citas es solo de recepción.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.JefeWebReprogramar, RutasWeb.ReprogramarCita)]
    public async Task ReprogramarCita_SinRolDeRecepcion_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Recepcion)]
    public async Task ReprogramarCita_SinTokenAntifalsificacion_Regresa400(string usuario)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.ReprogramarCita, new Dictionary<string, string>
        {
            ["Entrada.ClaveCita"] = Guid.NewGuid().ToString(),
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    /// <summary>La clave del espacio de la médica de las reprogramaciones a esa hora del 2026-12-14, o nula si no hay hora.</summary>
    private async Task<Guid?> EspacioAsync(string hora) =>
        hora.Length == 0
            ? null
            : await ConsultasPrueba.ClaveEspacioAsync(
                fabrica.CadenaConexion, UsuariosPrueba.MedicoReprogramacion, HorariosPrueba.FechaReprogramacion,
                TimeOnly.Parse(hora, CultureInfo.InvariantCulture));

    private async Task<string> EstadoEspaciosAsync(Guid? actual, Guid? nuevo)
    {
        var estados = new List<string>();
        foreach (var espacio in new List<Guid?> { actual, nuevo }.OfType<Guid>())
        {
            estados.Add(await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, espacio));
        }

        return string.Join(" → ", estados);
    }
}
