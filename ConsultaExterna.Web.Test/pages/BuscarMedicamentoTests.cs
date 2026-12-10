using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Web.Pages.Medicamentos;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using Microsoft.AspNetCore.WebUtilities;
using F = ConsultaExterna.Api.Test.Helpers.FarmaciaFalso;

namespace ConsultaExterna.Web.Test.pages;

public sealed class BuscarMedicamentoTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoWebMedicamentos;

    /// <summary>
    /// CU-16 desde la página. Farmacia falso responde según el JSON supuesto de ENV-004. La existencia
    /// que Farmacia no informa se muestra como "No disponible"; si Farmacia no responde la búsqueda, la
    /// página muestra el error de la API. Sin texto solo se abre la página. No toca la base.
    /// </summary>
    [Theory]
    [InlineData(Medico, F.BusquedaParacetamol, "010.000.0104.00 · Paracetamol · Tabletas 500 mg, caja con 10 · ORAL · Sí", "")]
    [InlineData(Medico, F.BusquedaMetformina, "010.000.1042.00 · Metformina · Tabletas 850 mg, caja con 30 · ORAL · No", "")]
    [InlineData(Medico, F.BusquedaFallasExistencia,
        "FALLA-500 · Amoxicilina · Cápsulas 500 mg · ORAL · No disponible; " +
        "FALLA-CONEXION · Ibuprofeno · Tabletas 400 mg · ORAL · No disponible; " +
        "FALLA-LENTA · Losartán · Tabletas 50 mg · ORAL · No disponible; " +
        "FALLA-INVALIDA · Omeprazol · Cápsulas 20 mg · ORAL · No disponible; " +
        "FALLA-NULA · Naproxeno · Tabletas 250 mg · ORAL · No disponible", "")]
    [InlineData(Medico, F.BusquedaSinResultados, "", BuscarModel.SinResultados)]
    [InlineData(Medico, "pa", "", "Escribe al menos 3 letras.")]
    [InlineData(Medico, "", "", "Captura el nombre del medicamento.")]
    [InlineData(Medico, F.BusquedaConError, "", MensajesError.FarmaciaNoDisponible)]
    [InlineData(Medico, null, "", "")]
    public async Task BuscarMedicamento(string usuario, string? busqueda, string filas, string mensajes)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(busqueda is null
            ? RutasWeb.BuscarMedicamento
            : QueryHelpers.AddQueryString(RutasWeb.BuscarMedicamento, "Busqueda", busqueda));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(filas, ClienteWeb.Filas(html));
        Assert.Equal(mensajes, ClienteWeb.Mensajes(html));
    }

    /// <summary>Buscar medicamentos es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebMedicamentos, RutasWeb.BuscarMedicamento)]
    public async Task BuscarMedicamento_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }
}
