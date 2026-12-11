using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Sustituye a Imagenología en las pruebas y responde según el contrato propuesto de ENV-006: la
/// región anatómica decide la respuesta, incluidas las fallas, y guarda la última solicitud recibida
/// de cada región para revisar qué se envió. El folio es <see cref="PrefijoFolio"/> con los últimos
/// doce caracteres de la clave. Sin el token de servicio de Consulta Externa responde 401.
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

        using var documento = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
        var solicitud = documento.RootElement.Clone();
        var region = solicitud.GetProperty("regionAnatomica").GetString()!;
        Solicitudes[region] = solicitud;

        if (region == FallaSinConexion)
        {
            throw new HttpRequestException("No se pudo conectar con Imagenología.");
        }

        if (region == FallaLenta)
        {
            // Nunca responde: lo corta el tiempo de espera del cliente.
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }

        return region switch
        {
            FallaConError => new HttpResponseMessage(HttpStatusCode.InternalServerError),
            FallaInvalida => new HttpResponseMessage(HttpStatusCode.Created) { Content = new StringContent("{ \"data\": ") },
            FallaNula => new HttpResponseMessage(HttpStatusCode.Created) { Content = new StringContent("null") },
            RegionRechazada => new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = JsonContent.Create(new { errors = new List<string> { MotivoEquipo, MotivoAgenda } }),
            },
            _ => Registrar(solicitud.GetProperty("clave").GetGuid(), solicitud.GetProperty("fechaSolicitud").GetString()!),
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
