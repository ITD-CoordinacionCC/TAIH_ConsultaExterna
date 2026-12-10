using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using F = ConsultaExterna.Api.Test.Helpers.FarmaciaFalso;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class MedicamentosControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Medico = UsuariosPrueba.MedicoMedicamentos;

    /// <summary>La búsqueda de Farmacia regresa 21 medicamentos: solo se toman los primeros 20.</summary>
    private const string VeinteMedicamentos = "G01 Genérico · Caja · ORAL · True; G02 Genérico · Caja · ORAL · True; G03 Genérico · Caja · ORAL · True; G04 Genérico · Caja · ORAL · True; G05 Genérico · Caja · ORAL · True; G06 Genérico · Caja · ORAL · True; G07 Genérico · Caja · ORAL · True; G08 Genérico · Caja · ORAL · True; G09 Genérico · Caja · ORAL · True; G10 Genérico · Caja · ORAL · True; G11 Genérico · Caja · ORAL · True; G12 Genérico · Caja · ORAL · True; G13 Genérico · Caja · ORAL · True; G14 Genérico · Caja · ORAL · True; G15 Genérico · Caja · ORAL · True; G16 Genérico · Caja · ORAL · True; G17 Genérico · Caja · ORAL · True; G18 Genérico · Caja · ORAL · True; G19 Genérico · Caja · ORAL · True; G20 Genérico · Caja · ORAL · True";

    /// <summary>
    /// CU-16 · Buscar medicamento del cuadro básico. Farmacia falso responde según el JSON supuesto de
    /// ENV-004. Cada medicamento lleva su existencia; si Farmacia no informa la de uno, queda nula
    /// ("None") y la búsqueda sigue. Si Farmacia no responde la búsqueda, 503. No toca la base.
    /// </summary>
    [Theory]
    [InlineData(Medico, F.BusquedaParacetamol, HttpStatusCode.OK, "010.000.0104.00 Paracetamol · Tabletas 500 mg, caja con 10 · ORAL · True")]
    [InlineData(Medico, F.BusquedaMetformina, HttpStatusCode.OK, "010.000.1042.00 Metformina · Tabletas 850 mg, caja con 30 · ORAL · False")]
    [InlineData(Medico, F.BusquedaFallasExistencia, HttpStatusCode.OK,
        "FALLA-500 Amoxicilina · Cápsulas 500 mg · ORAL · None; FALLA-CONEXION Ibuprofeno · Tabletas 400 mg · ORAL · None; " +
        "FALLA-LENTA Losartán · Tabletas 50 mg · ORAL · None; FALLA-INVALIDA Omeprazol · Cápsulas 20 mg · ORAL · None; " +
        "FALLA-NULA Naproxeno · Tabletas 250 mg · ORAL · None")]
    [InlineData(Medico, F.BusquedaMuchos, HttpStatusCode.OK, VeinteMedicamentos)]
    [InlineData(Medico, F.BusquedaSinResultados, HttpStatusCode.OK, "")]
    [InlineData(Medico, "pa", HttpStatusCode.BadRequest, "El campo busqueda debe tener al menos 3 caracteres.")]
    [InlineData(Medico, "", HttpStatusCode.BadRequest, "El campo busqueda es obligatorio.")]
    [InlineData(Medico, F.BusquedaConError, HttpStatusCode.ServiceUnavailable, MensajesError.FarmaciaNoDisponible)]
    [InlineData(Medico, F.BusquedaSinConexion, HttpStatusCode.ServiceUnavailable, MensajesError.FarmaciaNoDisponible)]
    [InlineData(Medico, F.BusquedaSinRespuesta, HttpStatusCode.ServiceUnavailable, MensajesError.FarmaciaNoDisponible)]
    [InlineData(Medico, F.BusquedaRespuestaInvalida, HttpStatusCode.ServiceUnavailable, MensajesError.FarmaciaNoDisponible)]
    [InlineData(Medico, F.BusquedaCuerpoNulo, HttpStatusCode.ServiceUnavailable, MensajesError.FarmaciaNoDisponible)]
    [InlineData(UsuariosPrueba.RecepcionMedicamentos, F.BusquedaParacetamol, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task BuscarMedicamentos(string usuario, string busqueda, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync($"{Rutas.Medicamentos}?busqueda={busqueda}");

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, Resumir(json));
    }

    /// <summary>La búsqueda de medicamentos no responde sin token.</summary>
    [Theory]
    [InlineData(Rutas.Medicamentos + "?busqueda=" + F.BusquedaParacetamol)]
    public async Task Medicamentos_SinToken_Regresa401(string ruta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>"clave nombre · presentación · vía · existencia" de cada medicamento, separados por "; ", o los errores.</summary>
    private static string Resumir(JsonDocument json) =>
        json.RootElement.TryGetProperty("errors", out var errores)
            ? string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()))
            : string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray()
                .Select(recurso => recurso.GetProperty("attributes"))
                .Select(medicamento =>
                    $"{medicamento.GetProperty("claveMedicamento").GetString()} {medicamento.GetProperty("nombreGenerico").GetString()} · " +
                    $"{medicamento.GetProperty("presentacion").GetString()} · {medicamento.GetProperty("viaAdministracion").GetString()} · " +
                    $"{Existencia(medicamento.GetProperty("hayExistencia"))}"));

    private static string Existencia(JsonElement hayExistencia) =>
        hayExistencia.ValueKind == JsonValueKind.Null ? "None" : hayExistencia.GetBoolean().ToString();
}
