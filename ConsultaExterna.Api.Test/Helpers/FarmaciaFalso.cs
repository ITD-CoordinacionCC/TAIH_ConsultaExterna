using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Sustituye a Farmacia en las pruebas y responde según el JSON supuesto de ENV-004: FAR-1 busca
/// medicamentos por texto y FAR-2 regresa la existencia de uno. Cada texto de búsqueda y cada clave
/// tienen una respuesta fija, incluidas las fallas. FAR-3 recibe recetas según el contrato acordado
/// de ENV-005: la clave del primer medicamento decide la respuesta, y guarda la última receta
/// recibida de cada folio para revisar qué se envió. Sin el token de servicio de Consulta Externa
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

    /// <summary>Con este medicamento, la receta queda parcial con vale.</summary>
    public const string ClaveConVale = "010.000.5165.00";

    /// <summary>Con este medicamento, Farmacia rechaza la receta con 400 y dos motivos.</summary>
    public const string ClaveRechazada = "010.000.9999.00";

    /// <summary>Con este medicamento, Farmacia responde 404 porque la clave no existe.</summary>
    public const string ClaveInexistente = "999.999.9999.99";

    public const string MotivoDosis = "La dosis excede el máximo diario.";
    public const string MotivoCantidad = "La cantidad excede lo autorizado.";
    public const string MotivoInexistente = "La clave del medicamento no existe en el cuadro básico.";
    public const string FallaRecetaConError = ExistenciaConError;
    public const string FallaRecetaSinConexion = ExistenciaSinConexion;
    public const string FallaRecetaLenta = ExistenciaSinRespuesta;
    public const string FallaRecetaInvalida = ExistenciaInvalida;
    public const string FallaRecetaNula = ExistenciaNula;

    /// <summary>Folio de Farmacia: el de Consulta Externa con este prefijo.</summary>
    public const string PrefijoFolio = "FAR-";

    /// <summary>Recetas recibidas por folio de referencia, en el JSON que llegó.</summary>
    private static readonly ConcurrentDictionary<string, JsonElement> Recetas = new();

    private static readonly Dictionary<string, (HttpStatusCode Codigo, List<string> Motivos)> Rechazos = new()
    {
        [ClaveRechazada] = (HttpStatusCode.BadRequest, [MotivoDosis, MotivoCantidad]),
        [ClaveInexistente] = (HttpStatusCode.NotFound, [MotivoInexistente]),
    };

    /// <summary>La receta que recibió Farmacia con ese folio, o nula si no recibió ninguna.</summary>
    public static JsonElement? Receta(string folioReferencia) =>
        Recetas.TryGetValue(folioReferencia, out var receta) ? receta : null;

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
        if (request.Method == HttpMethod.Post)
        {
            return await RecetaAsync(request, cancellationToken);
        }

        var parametros = QueryHelpers.ParseQuery(uri.Query);
        return uri.AbsolutePath == "/api/medicamentos"
            ? await BuscarAsync(parametros["busqueda"].ToString(), cancellationToken)
            : await ExistenciaAsync(parametros["claveMedicamento"].ToString(), cancellationToken);
    }

    private static async Task<HttpResponseMessage> BuscarAsync(string busqueda, CancellationToken cancellationToken)
    {
        var falla = await FallaAsync(busqueda, BusquedaConError, BusquedaSinConexion, BusquedaSinRespuesta, BusquedaRespuestaInvalida, BusquedaCuerpoNulo, cancellationToken);
        return falla ?? Ok(new { data = new { type = "medicamentos", attributes = Busquedas.GetValueOrDefault(busqueda, []) } });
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

    /// <summary>FAR-3: 201 con el estado que corresponde a la clave del primer medicamento, o 200 si ya tenía el folio.</summary>
    private static async Task<HttpResponseMessage> RecetaAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var documento = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
        var receta = documento.RootElement.GetProperty("data").GetProperty("attributes").Clone();
        var folio = receta.GetProperty("folioReferencia").GetString()!;
        var clave = receta.GetProperty("partidas")[0].GetProperty("claveMedicamento").GetString()!;
        var repetida = !Recetas.TryAdd(folio, receta);
        Recetas[folio] = receta;

        var falla = await FallaAsync(clave, FallaRecetaConError, FallaRecetaSinConexion, FallaRecetaLenta, FallaRecetaInvalida, FallaRecetaNula, cancellationToken);
        return falla ?? (Rechazos.TryGetValue(clave, out var rechazo) ? Rechazar(rechazo.Codigo, rechazo.Motivos) : Registrar(folio, clave, repetida));
    }

    private static HttpResponseMessage Rechazar(HttpStatusCode codigo, List<string> motivos) => new(codigo)
    {
        Content = JsonContent.Create(new
        {
            errors = motivos.Select(motivo => new { code = "RECETA_INVALIDA", title = "Receta inválida", detail = motivo, status = (int)codigo }),
        }),
    };

    private static HttpResponseMessage Registrar(string folio, string clave, bool repetida)
    {
        return new HttpResponseMessage(repetida ? HttpStatusCode.OK : HttpStatusCode.Created)
        {
            Content = JsonContent.Create(new
            {
                data = new
                {
                    type = "receta",
                    attributes = new
                    {
                        folioReceta = PrefijoFolio + folio,
                        estado = clave == ClaveConVale ? "PARCIAL_CON_VALE" : "LISTA_PARA_RECOGER",
                        foliosVales = clave == ClaveConVale ? new List<string> { "FAR-VAL-1" } : [],
                        observacionesClinicas = new List<string>(),
                        motivoRechazo = (string?)null,
                    },
                },
            }),
        };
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

    /// <summary>Medicamento como lo regresa Farmacia; la concentración ya viene en la presentación del falso.</summary>
    private static object Medicamento(string clave, string nombre, string presentacion) => new
    {
        claveMedicamento = clave, nombreGenerico = nombre, concentracion = string.Empty, presentacion, viasAdministracion = new List<string> { "ORAL" },
    };
}
