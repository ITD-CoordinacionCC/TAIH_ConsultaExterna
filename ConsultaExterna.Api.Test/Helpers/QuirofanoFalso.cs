using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ConsultaExterna.Api.Infrastructure.services;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Sustituye a Quirófano según su contrato (ENV-008, su REC-001). Publica un catálogo de dos procedimientos
/// y recibe solicitudes de cirugía: la clave del procedimiento decide la respuesta, incluidas las fallas de
/// <see cref="ReferenciasFalso"/>, y un procedimiento fuera del catálogo se rechaza con 400 y el formato de
/// errores del contrato del hospital. El folio es <c>QX-SOL-</c> con los últimos doce caracteres de la
/// <c>claveOrigen</c>. El catálogo falla según <see cref="CatalogoQuirofano.Falla"/>. Sin el token de
/// servicio de Consulta Externa responde 401.
/// </summary>
public sealed class QuirofanoFalso(CatalogoQuirofano catalogo) : HttpMessageHandler
{
    public const string Url = "http://quirofano.pruebas/";
    public const string Apendicectomia = "PRC-001";
    public const string Colecistectomia = "PRC-002";
    public const string ProcedimientoInexistente = "PRC-999";
    public const string ProcedimientoInvalido = "claveProcedimiento no existe en el catálogo.";

    /// <summary>Solicitudes recibidas por clave de procedimiento, en el JSON de sus <c>attributes</c>, con su <c>type</c> aparte.</summary>
    private static readonly ConcurrentDictionary<string, (string Tipo, JsonElement Atributos)> Recibidas = new();

    /// <summary>La solicitud que recibió Quirófano con ese procedimiento, o nula si no recibió ninguna.</summary>
    public static (string Tipo, JsonElement Atributos)? Recibida(string claveProcedimiento) =>
        Recibidas.TryGetValue(claveProcedimiento, out var solicitud) ? solicitud : null;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!await TrabajoSocialFalso.EsTokenDeServicioAsync(request))
        {
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        return request.RequestUri!.AbsolutePath == "/" + QuirofanoCliente.RutaProcedimientos
            ? await ReferenciasFalso.FallaAsync(catalogo.Falla ?? string.Empty, cancellationToken) ?? Catalogo()
            : await RecibirAsync(request, cancellationToken);
    }

    private static async Task<HttpResponseMessage> RecibirAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var documento = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
        var datos = documento.RootElement.GetProperty("data");
        var atributos = datos.GetProperty("attributes").Clone();
        var procedimiento = atributos.GetProperty("claveProcedimiento").GetString()!;
        Recibidas[procedimiento] = (datos.GetProperty("type").GetString()!, atributos);
        return await ReferenciasFalso.FallaAsync(procedimiento, cancellationToken)
            ?? (procedimiento is Apendicectomia or Colecistectomia ? Registrada(atributos) : Rechazada());
    }

    private static HttpResponseMessage Catalogo() => new(HttpStatusCode.OK)
    {
        Content = JsonContent.Create(new
        {
            data = new
            {
                type = "procedimientos",
                attributes = new[]
                {
                    new { claveProcedimiento = Apendicectomia, nombre = "Apendicectomía", especialidad = "CIRUGIA_GENERAL", duracionMinutos = 60 },
                    new { claveProcedimiento = Colecistectomia, nombre = "Colecistectomía laparoscópica", especialidad = "CIRUGIA_GENERAL", duracionMinutos = 90 },
                },
            },
        }),
    };

    private static HttpResponseMessage Registrada(JsonElement atributos) => new(HttpStatusCode.Created)
    {
        Content = JsonContent.Create(new
        {
            data = new
            {
                type = QuirofanoCliente.TipoSolicitud,
                attributes = new
                {
                    folioSolicitud = ReferenciasFalso.Folio(ReferenciasFalso.PrefijoQuirofano, atributos.GetProperty("claveOrigen").GetString()!),
                    estado = "SOLICITADA",
                    fechaSolicitud = "2026-12-10T09:00:02",
                    avisos = Array.Empty<object>(),
                },
            },
        }),
    };

    private static HttpResponseMessage Rechazada() => new(HttpStatusCode.BadRequest)
    {
        Content = JsonContent.Create(new
        {
            errors = new[] { new { code = "PROCEDIMIENTO_INVALIDO", title = "Bad Request", detail = ProcedimientoInvalido, status = 400 } },
        }),
    };
}

/// <summary>La falla del catálogo de Quirófano en la API de una prueba (una de <see cref="ReferenciasFalso"/>), o nula si responde.</summary>
public sealed class CatalogoQuirofano
{
    public string? Falla { get; set; }
}
