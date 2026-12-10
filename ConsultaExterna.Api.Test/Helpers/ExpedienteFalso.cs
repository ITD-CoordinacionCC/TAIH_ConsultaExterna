using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ConsultaExterna.Api.Test.BaseDatos;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Sustituye a Expediente Clínico en las pruebas según el contrato acordado de ENV-003. Responde 201
/// con el folio <c>EXP-&lt;folioReferencia&gt;</c>, o 200 con el mismo folio si ya tenía la nota, y
/// guarda la última nota recibida de cada folio para revisar qué se envió. Con los pacientes de las
/// fallas responde como ellas. Sin el token de servicio de Consulta Externa responde 401.
/// </summary>
public sealed class ExpedienteFalso : HttpMessageHandler
{
    public const string Url = "http://expediente.pruebas/";
    public const string PrefijoFolio = "EXP-";

    /// <summary>Notas recibidas por folio de referencia, en el JSON que llegó.</summary>
    private static readonly ConcurrentDictionary<string, JsonElement> Recibidas = new();

    private static readonly Dictionary<string, HttpStatusCode> Rechazos = new()
    {
        [PacientesPrueba.ClaveSinExpediente] = HttpStatusCode.NotFound,
        [PacientesPrueba.ClaveFallecido] = HttpStatusCode.Conflict,
        [PacientesPrueba.ClaveExpedienteConError] = HttpStatusCode.InternalServerError,
    };

    /// <summary>La nota que recibió Expediente con ese folio, o nula si no recibió ninguna.</summary>
    public static JsonElement? Nota(string folioReferencia) =>
        Recibidas.TryGetValue(folioReferencia, out var nota) ? nota : null;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!await TrabajoSocialFalso.EsTokenDeServicioAsync(request))
        {
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        using var documento = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
        var atributos = documento.RootElement.GetProperty("data").GetProperty("attributes");
        var paciente = atributos.GetProperty("pacienteUuid").GetString()!;
        if (Rechazos.TryGetValue(paciente, out var rechazo))
        {
            return new HttpResponseMessage(rechazo)
            {
                Content = JsonContent.Create(new { errors = new[] { new { code = "RECHAZO", title = "Rechazo", detail = "Rechazo simulado", status = (int)rechazo } } }),
            };
        }

        return await FallaAsync(paciente, cancellationToken) ?? Registrar(atributos);
    }

    /// <summary>La respuesta fallida que corresponde al paciente, o nula si el paciente no es de una falla.</summary>
    private static async Task<HttpResponseMessage?> FallaAsync(string paciente, CancellationToken cancellationToken)
    {
        if (paciente == PacientesPrueba.ClaveExpedienteSinConexion)
        {
            throw new HttpRequestException("No se pudo conectar con Expediente Clínico.");
        }

        if (paciente == PacientesPrueba.ClaveExpedienteLento)
        {
            // Nunca responde: lo corta el tiempo de espera del cliente.
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }

        return paciente == PacientesPrueba.ClaveExpedienteInvalido ? Cuerpo(HttpStatusCode.Created, "{ \"data\": ")
            : paciente == PacientesPrueba.ClaveExpedienteNulo ? Cuerpo(HttpStatusCode.Created, "null")
            : null;
    }

    /// <summary>Guarda la nota; con un folio que ya tenía responde 200 con el mismo folio, sin duplicarla.</summary>
    private static HttpResponseMessage Registrar(JsonElement atributos)
    {
        var folio = atributos.GetProperty("folioReferencia").GetString()!;
        var nueva = Recibidas.TryAdd(folio, atributos.Clone());
        return new HttpResponseMessage(nueva ? HttpStatusCode.Created : HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new
            {
                data = new
                {
                    type = "documentoClinico",
                    attributes = new { folioDocumento = PrefijoFolio + folio, estado = "FIRMADO", fechaRegistro = "2026-12-10T09:00:03" },
                },
            }),
        };
    }

    private static HttpResponseMessage Cuerpo(HttpStatusCode codigo, string contenido) => new(codigo) { Content = new StringContent(contenido) };
}
