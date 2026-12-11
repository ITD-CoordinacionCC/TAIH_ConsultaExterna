using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using Microsoft.AspNetCore.WebUtilities;
using H = ConsultaExterna.Api.Test.BaseDatos.HojaPrueba;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ConsultarHojaIndicacionesTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medica = UsuariosPrueba.MedicoHoja;
    private const string Encabezado = H.Paciente + " · " + UsuariosPrueba.MedicaDeLaHoja + " · Cardiología · 10/12/2026 08:55 · ";
    private const string Pendientes = " · " + IndicacionesModel.SinEstudios + " · " + IndicacionesModel.SinReferencias + " · ";
    private const string Estudios = " · Ultrasonido de Abdomen superior (ordinaria), folio " + EstudioPrueba.FolioSembrado + " " + Resultado +
        " Radiografía de Tórax (preferente), folio " + EstudioPrueba.FolioRadiografia + " " + Resultado +
        " · Quirófano (preferente): " + ReferenciaPrueba.MotivoSembrado + ", folio " + ReferenciaPrueba.FolioDestinoSembrado + " · ";

    /// <summary>Cada estudio enlaza a su resultado (CU-15).</summary>
    private const string Resultado = "Ver resultado";

    /// <summary>
    /// CU-20 desde la página. La consulta se indica por la hora de su cita de hoy con la médica de la
    /// hoja (<see cref="HojaPrueba"/>), o no existe. Cualquier médico ve la hoja de una consulta
    /// cerrada, con la fecha en hora local, y la puede imprimir; si la API la rechaza, la página
    /// muestra el error y no ofrece imprimir. Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Medica, H.Completa,
        Encabezado + "I10 Hipertensión esencial (primaria) (principal), E11.9 Diabetes mellitus tipo 2 sin complicaciones (secundario) · " +
        H.PlanCompleta + " · " + RecetaPrueba.FolioHoja + " · Farmacia " + RecetaPrueba.FolioFarmaciaSembrado + " · lista para recoger" +
        Estudios + "10/01/2027", "", true)]
    [InlineData(UsuariosPrueba.MedicoCierre, H.SinSeguimiento,
        Encabezado + "E11.9 Diabetes mellitus tipo 2 sin complicaciones (principal) · " + H.PlanSinSeguimiento + " · " + IndicacionesModel.SinReceta + Pendientes +
        IndicacionesModel.SinSeguimiento, "", true)]
    [InlineData(Medica, H.Abierta, "", MensajesError.ConsultaSinCerrar, false)]
    [InlineData(Medica, ClavesConsulta.Inexistente, "", MensajesError.ConsultaNoEncontrada, false)]
    public async Task ConsultarHojaIndicaciones(string usuario, string consulta, string hoja, string mensajes, bool imprimible)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicaDeLaHoja, consulta);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(
            QueryHelpers.AddQueryString(RutasWeb.HojaIndicaciones, "ClaveConsulta", claveConsulta.ToString()));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(hoja, ClienteWeb.Datos(html));
        Assert.Equal(mensajes, ClienteWeb.Mensajes(html));
        Assert.Equal(imprimible, html.Contains("id=\"imprimir\"", StringComparison.Ordinal));
    }

    /// <summary>La hoja de indicaciones es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebHoja, RutasWeb.HojaIndicaciones)]
    public async Task ConsultarHojaIndicaciones_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }
}
