using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using E = ConsultaExterna.Api.Test.BaseDatos.EstudioPrueba;
using I = ConsultaExterna.Api.Test.Helpers.ImagenologiaFalso;

namespace ConsultaExterna.Web.Test.pages;

public sealed class SolicitarEstudioTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoEstudio;
    private const string Sin = "sin estudios";

    /// <summary>En los resultados esperados, el folio que Imagenología dio al último estudio de la consulta.</summary>
    private const string Folio = "{folio}";

    /// <summary>
    /// CU-14 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La consulta se
    /// indica por la hora de su cita con el médico del estudio (<see cref="EstudioPrueba"/>), o es la de
    /// otro médico; el estudio llega como "tipo|región|justificación|prioridad". La página muestra al
    /// paciente si la consulta está en la agenda de hoy, y después de cada solicitud el folio de
    /// Imagenología. Al final se revisan los estudios de la consulta: los rechazos no guardan nada.
    /// </summary>
    [Theory]
    [InlineData(Medico, E.Completa, EntradaEstudio.Radiografia + "|Tórax|Tos persistente de tres semanas|" + EntradaEstudio.Preferente,
        "Paciente del estudio · 12:00 a 12:30 · Consultorio 1", "Estudio solicitado a Imagenología con el folio " + Folio + ".",
        "Radiografia · Tórax · Tos persistente de tres semanas · Preferente · " + Folio + " · 2026-12-10T15:00:00Z")]
    [InlineData(Medico, E.Validacion, EntradaEstudio.Ultrasonido + "||Dolor abdominal|" + EntradaEstudio.Ordinaria,
        "Paciente del estudio · 12:30 a 13:00 · Consultorio 1", "Captura la región anatómica.", Sin)]
    [InlineData(Medico, E.Rechazada, EntradaEstudio.Tomografia + "|" + I.RegionRechazada + "|Sospecha de masa|" + EntradaEstudio.Preferente,
        "Paciente del estudio · 13:00 a 13:30 · Consultorio 1", "Imagenología rechazó la solicitud: " + I.MotivoEquipo + "; " + I.MotivoAgenda, Sin)]
    [InlineData(Medico, E.Fallas, EntradaEstudio.Radiografia + "|" + I.FallaConError + "|Fractura|" + EntradaEstudio.Ordinaria,
        "Paciente del estudio · 13:30 a 14:00 · Consultorio 1", MensajesError.ImagenologiaNoDisponible, Sin)]
    [InlineData(Medico, E.Cerrada, EntradaEstudio.Radiografia + "|Rodilla izquierda|Gonalgia|" + EntradaEstudio.Ordinaria,
        "Paciente del estudio · 14:00 a 14:30 · Consultorio 1", MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, EntradaEstudio.Radiografia + "|Tobillo derecho|Esguince|" + EntradaEstudio.Ordinaria,
        "", MensajesError.ConsultaDeOtroMedico, Sin)]
    public async Task SolicitarEstudio(string usuario, string consulta, string estudio, string paciente, string mensajes, string guardados)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDelEstudio, consulta);
        var campos = estudio.Split('|');
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (pagina, respuesta) = await cliente.SolicitarEstudioAsync(claveConsulta, new()
        {
            ["Entrada.TipoEstudio"] = campos[0],
            ["Entrada.RegionAnatomica"] = campos[1],
            ["Entrada.JustificacionClinica"] = campos[2],
            ["Entrada.Prioridad"] = campos[3],
        });
        using var _ = respuesta;

        var folio = await ConsultasPrueba.UltimoFolioEstudioAsync(fabrica.CadenaConexion, claveConsulta) ?? Folio;
        Assert.Equal(paciente, ClienteWeb.Datos(pagina));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(mensajes.Replace(Folio, folio), ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(guardados.Replace(Folio, folio), await ConsultasPrueba.EstudiosAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Solicitar estudios es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebEstudio, RutasWeb.SolicitarEstudio)]
    public async Task SolicitarEstudio_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Medico, EntradaEstudio.Radiografia, EntradaEstudio.Ordinaria)]
    public async Task SolicitarEstudio_SinTokenAntifalsificacion_Regresa400(string usuario, string tipo, string prioridad)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.SolicitarEstudio, new Dictionary<string, string>
        {
            ["ClaveConsulta"] = Guid.NewGuid().ToString(),
            ["Entrada.TipoEstudio"] = tipo,
            ["Entrada.RegionAnatomica"] = "Tórax",
            ["Entrada.JustificacionClinica"] = "Tos",
            ["Entrada.Prioridad"] = prioridad,
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
