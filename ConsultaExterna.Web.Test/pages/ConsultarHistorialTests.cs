using System.Net;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ConsultarHistorialTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoHistorial;
    private const string ConHistorial = PacientesPrueba.ClaveHistorial;
    private const string Cerrada = " · " + UsuariosPrueba.MedicoDelHistorial + " · " + HistorialModel.SinDiagnosticos + " · Cerrada · " + HistorialModel.SinReceta + " · " + HistorialModel.SinEstudios + " · " + Hoja;

    /// <summary>
    /// Solo las consultas cerradas tienen el botón de su hoja de indicaciones (CU-20); cada estudio
    /// enlaza a su resultado (CU-15).
    /// </summary>
    private const string Hoja = "Hoja de indicaciones";

    /// <summary>La abierta de hoy y las nueve últimas del 2026-12-09, en hora local (UTC-6).</summary>
    private const string PaginaUno =
        "10/12/2026 10:05 · " + UsuariosPrueba.MedicaPreventivas + " · E11.9 Diabetes mellitus tipo 2 sin complicaciones (principal), " +
        "I10 Hipertensión esencial (primaria) (secundario) · Abierta · " + HistorialModel.SinReceta + " · " + HistorialModel.SinEstudios + " · ; " +
        "09/12/2026 12:30" + Cerrada + "; 09/12/2026 12:00" + Cerrada + "; 09/12/2026 11:30" + Cerrada + "; " +
        "09/12/2026 11:00" + Cerrada + "; 09/12/2026 10:30" + Cerrada + "; 09/12/2026 10:00" + Cerrada + "; " +
        "09/12/2026 09:30" + Cerrada + "; 09/12/2026 09:00" + Cerrada + "; 09/12/2026 08:30" + Cerrada;

    /// <summary>
    /// CU-13 desde la página. El paciente del historial tiene once consultas de dos médicos (ver
    /// <see cref="HistorialPrueba"/>); la página las muestra en páginas de diez, de la más reciente a
    /// la más antigua, con la fecha en hora local, y ofrece "Anterior" desde la página 2 y "Siguiente"
    /// si la página vino llena. Una página inválida muestra el error de la API. Es una consulta: nunca
    /// guarda.
    /// </summary>
    [Theory]
    [InlineData(Medico, ConHistorial, "1", PaginaUno, "", "Siguiente")]
    [InlineData(Medico, ConHistorial, "2",
        "09/12/2026 08:00 · " + UsuariosPrueba.MedicoDelHistorial + " · J00 Rinofaringitis aguda (resfriado común) (principal) · Cerrada · " +
        RecetaPrueba.FolioHistorial + " · Farmacia " + RecetaPrueba.FolioFarmaciaSembrado + " · lista para recoger · " +
        "Ultrasonido de Abdomen superior Ver resultado Radiografía de Tórax Ver resultado · " + Hoja,
        "", "Anterior")]
    [InlineData(Medico, PacientesPrueba.ClaveSinHistorial, "1", "", HistorialModel.SinConsultas, "")]
    [InlineData(Medico, ConHistorial, "0", "", "El campo pagina debe ser 1 o mayor. " + HistorialModel.SinConsultas, "")]
    public async Task ConsultarHistorial(
        string usuario, string clavePaciente, string pagina, string filas, string mensajes, string navegacion)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(QueryHelpers.AddQueryString(
            RutasWeb.Historial, new Dictionary<string, string?> { ["ClavePaciente"] = clavePaciente, ["Pagina"] = pagina }));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(filas, ClienteWeb.Filas(html));
        Assert.Equal(mensajes, ClienteWeb.Mensajes(html));
        Assert.Equal(navegacion, string.Join(" ", new List<string> { "Anterior", "Siguiente" }.Where(boton => html.Contains($">{boton}</a>"))));
    }

    /// <summary>El historial es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebHistorial, RutasWeb.Historial)]
    public async Task ConsultarHistorial_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }
}
