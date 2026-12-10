using System.Net;
using System.Net.Http.Json;
using ConsultaExterna.Api.Domain.Constantes;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Sustituye a Farmacia en las pruebas y responde según el JSON supuesto de ENV-004: FAR-1 busca
/// medicamentos por texto y FAR-2 regresa la existencia de uno. Cada texto de búsqueda y cada clave
/// tienen una respuesta fija, incluidas las fallas. Sin el token de servicio de Consulta Externa
/// responde 401.
/// </summary>
public sealed class FarmaciaFalso : HttpMessageHandler
{
    public const string Url = "http://farmacia.pruebas/";

    public const string BusquedaParacetamol = "parac";
    public const string BusquedaMetformina = "METF";
    public const string BusquedaSinResultados = "xyz";
    public const string BusquedaFallasExistencia = "fallas";
    public const string BusquedaMuchos = "muchos";
    public const string BusquedaConError = "error";
    public const string BusquedaSinConexion = "sinconexion";
    public const string BusquedaSinRespuesta = "sinrespuesta";
    public const string BusquedaRespuestaInvalida = "invalida";
    public const string BusquedaCuerpoNulo = "nula";

    public const string ClaveParacetamol = "010.000.0104.00";
    public const string ClaveMetformina = "010.000.1042.00";
    private const string ExistenciaConError = "FALLA-500";
    private const string ExistenciaSinConexion = "FALLA-CONEXION";
    private const string ExistenciaSinRespuesta = "FALLA-LENTA";
    private const string ExistenciaInvalida = "FALLA-INVALIDA";
    private const string ExistenciaNula = "FALLA-NULA";

    /// <summary>Cuántos medicamentos regresa la búsqueda que pasa del tope de resultados.</summary>
    public const int CantidadMuchos = 21;

    private static readonly Dictionary<string, List<object>> Busquedas = new()
    {
        [BusquedaParacetamol] = [Medicamento(ClaveParacetamol, "Paracetamol", "Tabletas 500 mg, caja con 10")],
        [BusquedaMetformina] = [Medicamento(ClaveMetformina, "Metformina", "Tabletas 850 mg, caja con 30")],
        [BusquedaFallasExistencia] =
        [
            Medicamento(ExistenciaConError, "Amoxicilina", "Cápsulas 500 mg"),
            Medicamento(ExistenciaSinConexion, "Ibuprofeno", "Tabletas 400 mg"),
            Medicamento(ExistenciaSinRespuesta, "Losartán", "Tabletas 50 mg"),
            Medicamento(ExistenciaInvalida, "Omeprazol", "Cápsulas 20 mg"),
            Medicamento(ExistenciaNula, "Naproxeno", "Tabletas 250 mg"),
        ],
        [BusquedaMuchos] = Enumerable.Range(1, CantidadMuchos).Select(numero => Medicamento($"G{numero:00}", "Genérico", "Caja")).ToList(),
    };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!await TrabajoSocialFalso.EsTokenDeServicioAsync(request))
        {
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        var uri = request.RequestUri!;
        var parametros = QueryHelpers.ParseQuery(uri.Query);
        return uri.AbsolutePath == "/api/medicamentos"
            ? await BuscarAsync(parametros["busqueda"].ToString(), cancellationToken)
            : await ExistenciaAsync(parametros["claveMedicamento"].ToString(), cancellationToken);
    }

    private static async Task<HttpResponseMessage> BuscarAsync(string busqueda, CancellationToken cancellationToken)
    {
        var falla = await FallaAsync(busqueda, BusquedaConError, BusquedaSinConexion, BusquedaSinRespuesta, BusquedaRespuestaInvalida, BusquedaCuerpoNulo, cancellationToken);
        return falla ?? Ok(new { data = Busquedas.GetValueOrDefault(busqueda, []) });
    }

    private static async Task<HttpResponseMessage> ExistenciaAsync(string clave, CancellationToken cancellationToken)
    {
        var falla = await FallaAsync(clave, ExistenciaConError, ExistenciaSinConexion, ExistenciaSinRespuesta, ExistenciaInvalida, ExistenciaNula, cancellationToken);
        return falla ?? Ok(new
        {
            data = new
            {
                type = "existencia",
                attributes = new { claveMedicamento = clave, disponible = clave != ClaveMetformina, cantidadDisponible = clave == ClaveMetformina ? 0 : 120 },
            },
        });
    }

    /// <summary>La respuesta fallida que corresponde al valor, o nula si el valor no es de una falla.</summary>
    private static async Task<HttpResponseMessage?> FallaAsync(
        string valor, string conError, string sinConexion, string sinRespuesta, string invalida, string nula, CancellationToken cancellationToken)
    {
        if (valor == sinConexion)
        {
            throw new HttpRequestException("No se pudo conectar con Farmacia.");
        }

        if (valor == sinRespuesta)
        {
            // Nunca responde: lo corta el tiempo de espera del cliente.
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }

        return valor == conError ? new HttpResponseMessage(HttpStatusCode.InternalServerError)
            : valor == invalida ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{ \"data\": ") }
            : valor == nula ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("null") }
            : null;
    }

    private static HttpResponseMessage Ok(object cuerpo) => new(HttpStatusCode.OK) { Content = JsonContent.Create(cuerpo) };

    private static object Medicamento(string clave, string nombre, string presentacion) => new
    {
        type = "medicamento",
        attributes = new { claveMedicamento = clave, nombreGenerico = nombre, presentacion, viaAdministracion = "ORAL" },
    };
}
