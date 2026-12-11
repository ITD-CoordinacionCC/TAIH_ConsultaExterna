using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using Microsoft.AspNetCore.WebUtilities;
using I = ConsultaExterna.Api.Test.Helpers.ImagenologiaFalso;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ConsultarResultadoEstudioTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoEstudio;
    private const string Inexistente = "";

    /// <summary>
    /// CU-15 desde la página. El estudio se indica por su folio de Imagenología (ver
    /// <see cref="EstudioPrueba"/>), o no existe. Cualquier médico ve su estado y, si ya está
    /// interpretado, su informe, con las fechas en hora local (UTC-6); si la API lo rechaza, la
    /// página muestra el error. Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Medico, I.FolioInterpretado,
        "Tomografía de Cráneo (preferente), folio " + I.FolioInterpretado + " · Interpretado · 10/12/2026 07:00 · 10/12/2026 07:20 · " +
        I.Hallazgos + " · " + I.Conclusion + " · " + I.Radiologo + ", cédula " + I.CedulaRadiologo + " · 10/12/2026 08:00", "")]
    [InlineData(UsuariosPrueba.MedicoHistorial, I.FolioProgramado,
        "Radiografía de Tórax (ordinaria), folio " + I.FolioProgramado + " · Programado · 10/12/2026 07:00 · " + ResultadoModel.SinFecha,
        ResultadoModel.InformePendiente)]
    [InlineData(Medico, I.FallaConError, "", MensajesError.ImagenologiaNoDisponible)]
    [InlineData(Medico, Inexistente, "", MensajesError.EstudioNoEncontrado)]
    public async Task ConsultarResultadoEstudio(string usuario, string folio, string resultado, string mensajes)
    {
        var claveEstudio = await ConsultasPrueba.ClaveEstudioAsync(fabrica.CadenaConexion, folio);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(
            QueryHelpers.AddQueryString(RutasWeb.ResultadoEstudio, "ClaveEstudio", claveEstudio.ToString()));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(resultado, ClienteWeb.Datos(html));
        Assert.Equal(mensajes, ClienteWeb.Mensajes(html));
    }

    /// <summary>El resultado de un estudio es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebEstudio, RutasWeb.ResultadoEstudio)]
    public async Task ConsultarResultadoEstudio_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }
}
