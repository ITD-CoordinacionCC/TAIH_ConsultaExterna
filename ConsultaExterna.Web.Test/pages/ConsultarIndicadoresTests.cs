using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Indicadores;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ConsultarIndicadoresTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Jefe = UsuariosPrueba.JefeWebIndicadores;
    private const string Pediatria = "Pediatría";
    private const string PediatriaSemana = Pediatria + " · 20.0 · 3.5 · 2 · 1";
    private const string TraumaSemana = "Traumatología y Ortopedia · 7.0 · 15.5 · 1 · 1";

    /// <summary>
    /// CU-21 desde la página, sobre las citas de noviembre de <see cref="IndicadoresPrueba"/>. Cada
    /// fila es "especialidad · espera promedio · días promedio · atendidas · canceladas". La consulta
    /// llega como "desde|hasta|especialidad"; sin ningún filtro solo se muestra el formulario. Es una
    /// consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Jefe, "2026-11-01|2026-11-07|", PediatriaSemana + "; " + TraumaSemana, "")]
    [InlineData(Jefe, "2026-11-01|2026-12-01|" + Pediatria, Pediatria + " · 16.7 · 3.0 · 3 · 1", "")]
    [InlineData(Jefe, "2026-11-06|2026-11-09|", "Traumatología y Ortopedia · " + OportunidadModel.SinDato + " · 2.0 · 0 · 0", "")]
    [InlineData(Jefe, "2026-11-11|2026-11-30|", "", OportunidadModel.SinCitas)]
    [InlineData(Jefe, "2026-11-07|2026-11-01|", "", MensajesError.RangoInvertido)]
    [InlineData(Jefe, "|2026-11-07|", "", "Captura la fecha desde.")]
    [InlineData(Jefe, "", "", "")]
    public async Task ConsultarIndicadores(string usuario, string consulta, string filas, string mensajes)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);
        var antes = await ConsultasPrueba.ContarCitasAsync(fabrica.CadenaConexion, IndicadoresPrueba.Pediatria);

        using var respuesta = await cliente.GetAsync(await RutaAsync(consulta));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(filas, ClienteWeb.Filas(html));
        Assert.Equal(mensajes, ClienteWeb.Mensajes(html));
        Assert.Equal(antes, await ConsultasPrueba.ContarCitasAsync(fabrica.CadenaConexion, IndicadoresPrueba.Pediatria));
    }

    /// <summary>Los indicadores son solo del jefe de servicio.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebIndicadores, RutasWeb.IndicadoresOportunidad)]
    public async Task ConsultarIndicadores_SinRolDeJefe_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    /// <summary>La ruta de la página con los filtros "desde|hasta|especialidad", o sin filtros si la consulta está vacía.</summary>
    private async Task<string> RutaAsync(string consulta)
    {
        if (consulta.Length == 0)
        {
            return RutasWeb.IndicadoresOportunidad;
        }

        var partes = consulta.Split('|');
        var especialidad = partes[2].Length == 0
            ? string.Empty
            : (await ConsultasPrueba.ClaveEspecialidadAsync(fabrica.CadenaConexion, partes[2])).ToString();
        return QueryHelpers.AddQueryString(RutasWeb.IndicadoresOportunidad, new Dictionary<string, string?>
        {
            ["Desde"] = partes[0],
            ["Hasta"] = partes[1],
            ["ClaveEspecialidad"] = especialidad,
        });
    }
}
