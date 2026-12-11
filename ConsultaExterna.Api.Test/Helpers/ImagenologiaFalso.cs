using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Sustituye a Imagenología en las pruebas y responde según los contratos propuestos de ENV-006 y
/// ENV-007. Al solicitar un estudio, la región anatómica decide la respuesta, incluidas las fallas, y
/// guarda la última solicitud recibida de cada región para revisar qué se envió; el folio es
/// <see cref="PrefijoFolio"/> con los últimos doce caracteres de la clave. Al consultar un estudio, su
/// folio decide la respuesta. Sin el token de servicio de Consulta Externa responde 401.
/// </summary>
public sealed class ImagenologiaFalso : HttpMessageHandler
{
    public const string Url = "http://imagenologia.pruebas/";

    public const string PrefijoFolio = "IMG-SOL-";

    /// <summary>Con esta región, Imagenología rechaza la solicitud con 400 y dos motivos.</summary>
    public const string RegionRechazada = "Región no disponible";

    public const string MotivoEquipo = "El equipo de tomografía está en mantenimiento.";
    public const string MotivoAgenda = "No hay agenda para estudios preferentes.";

    public const string FallaConError = "FALLA-500";
    public const string FallaSinConexion = "FALLA-CONEXION";
    public const string FallaLenta = "FALLA-LENTA";
    public const string FallaInvalida = "FALLA-INVALIDA";
    public const string FallaNula = "FALLA-NULA";

    /// <summary>Al consultarlo, el estudio está interpretado y tiene informe.</summary>
    public const string FolioInterpretado = "IMG-SOL-INTERPRETADA";

    /// <summary>Al consultarlo, el estudio está programado, sin realizar ni informe.</summary>
    public const string FolioProgramado = "IMG-SOL-PROGRAMADA";

    /// <summary>Al consultarlo, Imagenología responde 404: no encuentra el folio que ella dio.</summary>
    public const string FolioPerdido = "IMG-SOL-PERDIDA";

    public const string Hallazgos = "Sin lesiones ocupativas";
    public const string Conclusion = "Tomografía de cráneo normal";
    public const string Radiologo = "Luis Herrera Soto";
    public const string CedulaRadiologo = "87654321";

    /// <summary>Los folios que se pueden consultar, en el orden en que se siembran.</summary>
    public static readonly List<string> FoliosConsultables =
        [FolioInterpretado, FolioProgramado, FolioPerdido, FallaConError, FallaSinConexion, FallaLenta, FallaInvalida, FallaNula];

    /// <summary>Solicitudes recibidas por región anatómica, en el JSON que llegó.</summary>
    private static readonly ConcurrentDictionary<string, JsonElement> Solicitudes = new();

    /// <summary>La solicitud que recibió Imagenología con esa región, o nula si no recibió ninguna.</summary>
    public static JsonElement? Solicitud(string? region) =>
        region is not null && Solicitudes.TryGetValue(region, out var solicitud) ? solicitud : null;

    /// <summary>El folio que Imagenología da a la solicitud con esa clave.</summary>
    public static string Folio(Guid clave) => PrefijoFolio + clave.ToString()[^12..];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!await TrabajoSocialFalso.EsTokenDeServicioAsync(request))
        {
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        if (request.Method == HttpMethod.Get)
        {
            return await EstudioAsync(Uri.UnescapeDataString(request.RequestUri!.Segments[^1]), cancellationToken);
        }

        using var documento = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
        var solicitud = documento.RootElement.Clone();
        var region = solicitud.GetProperty("regionAnatomica").GetString()!;
        Solicitudes[region] = solicitud;
        return await FallaAsync(region, cancellationToken)
            ?? (region == RegionRechazada
                ? new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = JsonContent.Create(new { errors = new List<string> { MotivoEquipo, MotivoAgenda } }),
                }
                : Registrar(solicitud.GetProperty("clave").GetGuid(), solicitud.GetProperty("fechaSolicitud").GetString()!));
    }

    /// <summary>ENV-007: el estudio que corresponde al folio, 404 si es el perdido, o la falla.</summary>
    private static async Task<HttpResponseMessage> EstudioAsync(string folio, CancellationToken cancellationToken) =>
        await FallaAsync(folio, cancellationToken) ?? folio switch
        {
            FolioPerdido => new HttpResponseMessage(HttpStatusCode.NotFound),
            FolioInterpretado => Estudio(folio, "INTERPRETADA", "2026-12-10T13:20:00Z", new
            {
                hallazgos = Hallazgos,
                conclusion = Conclusion,
                radiologo = new { nombre = Radiologo, cedulaProfesional = CedulaRadiologo },
                fechaInterpretacion = "2026-12-10T14:00:00Z",
            }),
            _ => Estudio(folio, "PROGRAMADA", null, null),
        };

    private static HttpResponseMessage Estudio(string folio, string estado, string? fechaRealizacion, object? informe) => new(HttpStatusCode.OK)
    {
        Content = JsonContent.Create(new
        {
            data = new
            {
                type = "solicitudEstudio",
                attributes = new { folioSolicitud = folio, estado, fechaProgramada = "2026-12-10T13:00:00Z", fechaRealizacion, informe },
            },
        }),
    };

    /// <summary>La respuesta fallida que corresponde al valor, o nula si el valor no es de una falla.</summary>
    private static async Task<HttpResponseMessage?> FallaAsync(string valor, CancellationToken cancellationToken)
    {
        if (valor == FallaSinConexion)
        {
            throw new HttpRequestException("No se pudo conectar con Imagenología.");
        }

        if (valor == FallaLenta)
        {
            // Nunca responde: lo corta el tiempo de espera del cliente.
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }

        return valor switch
        {
            FallaConError => new HttpResponseMessage(HttpStatusCode.InternalServerError),
            FallaInvalida => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{ \"data\": ") },
            FallaNula => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("null") },
            _ => null,
        };
    }

    private static HttpResponseMessage Registrar(Guid clave, string fechaSolicitud) => new(HttpStatusCode.Created)
    {
        Content = JsonContent.Create(new
        {
            data = new
            {
                type = "solicitudEstudio",
                attributes = new { folioSolicitud = Folio(clave), estado = "SOLICITADA", fechaSolicitud },
            },
        }),
    };
}
