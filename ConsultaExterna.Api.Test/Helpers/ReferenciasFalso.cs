using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Sustituye a los servicios destino de las referencias (CU-18) y responde según su contrato: ENV-009
/// (Piso Hospitalario), ENV-010 (Urgencias) y ENV-002 (Trabajo Social, por medio de
/// <see cref="TrabajoSocialFalso"/>). Quirófano tiene su propio falso (<see cref="QuirofanoFalso"/>). El motivo decide la respuesta, incluidas las fallas, y se guarda la
/// última referencia recibida por cada destino y motivo para revisar qué se envió. El folio es el
/// prefijo del destino con los últimos doce caracteres de la clave (o, en Urgencias, del folio de
/// Consulta Externa) sin guiones; Urgencias responde sin <c>data</c> ni <c>attributes</c>. Sin el token
/// de servicio de Consulta Externa responde 401.
/// </summary>
public sealed class ReferenciasFalso(string prefijo) : HttpMessageHandler
{
    public const string UrlPisoHospitalario = "http://piso-hospitalario.pruebas/";
    public const string UrlUrgencias = "http://urgencias.pruebas/";

    public const string PrefijoQuirofano = "QX-SOL-";
    public const string PrefijoPisoHospitalario = "PH-SOL-";
    public const string PrefijoUrgencias = "URG-REF-";
    public const string PrefijoTrabajoSocial = "TS-CAN-";

    /// <summary>Con este motivo, el destino rechaza la referencia con 400 y dos motivos.</summary>
    public const string MotivoRechazado = "Paciente no candidato";

    public const string MotivoCupo = "No hay camas disponibles.";
    public const string MotivoDatos = "Falta la valoración preoperatoria.";

    public const string FallaConError = "FALLA-500";
    public const string FallaSinConexion = "FALLA-CONEXION";
    public const string FallaLenta = "FALLA-LENTA";
    public const string FallaInvalida = "FALLA-INVALIDA";
    public const string FallaNula = "FALLA-NULA";

    /// <summary>Referencias recibidas por prefijo del destino y motivo, en el JSON que llegó.</summary>
    private static readonly ConcurrentDictionary<string, JsonElement> Recibidas = new();

    /// <summary>La referencia que recibió el destino con ese motivo, o nula si no recibió ninguna.</summary>
    public static JsonElement? Recibida(string prefijoDestino, string motivo) =>
        Recibidas.TryGetValue(prefijoDestino + motivo, out var referencia) ? referencia : null;

    /// <summary>El folio que el destino da a la referencia con esa clave o ese folio de Consulta Externa.</summary>
    public static string Folio(string prefijoDestino, string identificador) =>
        prefijoDestino + identificador.Replace("-", string.Empty, StringComparison.Ordinal)[^12..];

    /// <summary>Recibe una referencia en el destino con ese prefijo y responde según su motivo.</summary>
    public static async Task<HttpResponseMessage> ResponderAsync(HttpRequestMessage request, string prefijoDestino, CancellationToken cancellationToken)
    {
        using var documento = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
        var referencia = documento.RootElement.Clone();
        var motivo = referencia.GetProperty("motivo").GetString()!;
        Recibidas[prefijoDestino + motivo] = referencia;
        return await FallaAsync(motivo, cancellationToken)
            ?? (motivo == MotivoRechazado
                ? new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = JsonContent.Create(new { errors = new List<string> { MotivoCupo, MotivoDatos } }),
                }
                : Registrar(prefijoDestino, referencia));
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        await TrabajoSocialFalso.EsTokenDeServicioAsync(request)
            ? await ResponderAsync(request, prefijo, cancellationToken)
            : new HttpResponseMessage(HttpStatusCode.Unauthorized);

    /// <summary>La respuesta fallida que corresponde al motivo, o nula si el motivo no es de una falla.</summary>
    public static async Task<HttpResponseMessage?> FallaAsync(string motivo, CancellationToken cancellationToken)
    {
        if (motivo == FallaSinConexion)
        {
            throw new HttpRequestException("No se pudo conectar con el servicio destino.");
        }

        if (motivo == FallaLenta)
        {
            // Nunca responde: lo corta el tiempo de espera del cliente.
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }

        return motivo switch
        {
            FallaConError => new HttpResponseMessage(HttpStatusCode.InternalServerError),
            FallaInvalida => new HttpResponseMessage(HttpStatusCode.Created) { Content = new StringContent("{ \"data\": ") },
            FallaNula => new HttpResponseMessage(HttpStatusCode.Created) { Content = new StringContent("null") },
            _ => null,
        };
    }

    private static HttpResponseMessage Registrar(string prefijoDestino, JsonElement referencia)
    {
        if (prefijoDestino == PrefijoUrgencias)
        {
            var folioUrgencias = Folio(prefijoDestino, referencia.GetProperty("folioReferencia").GetString()!);
            return new HttpResponseMessage(HttpStatusCode.Created)
            {
                Content = JsonContent.Create(new { folioSolicitud = folioUrgencias, estado = "SOLICITADA", fecha = "2026-12-10T09:00:02" }),
            };
        }

        return new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = JsonContent.Create(new
            {
                data = new
                {
                    type = "referencia",
                    attributes = new
                    {
                        folioSolicitud = Folio(prefijoDestino, referencia.GetProperty("clave").GetString()!),
                        estado = "SOLICITADA",
                        fechaSolicitud = "2026-12-10T15:00:02Z",
                    },
                },
            }),
        };
    }
}
