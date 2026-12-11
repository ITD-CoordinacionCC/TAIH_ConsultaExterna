using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>Un servicio destino de las referencias (CU-18): su nombre para los mensajes y el error cuando no está disponible.</summary>
internal sealed record DestinoHttp(string Nombre, string NoDisponible);

/// <summary>La respuesta de un destino que registró la referencia: el folio que le dio.</summary>
internal interface IFolioDestino
{
    string FolioSolicitud { get; }
}

/// <summary>
/// Envío de una referencia a su servicio destino, común a ENV-002, ENV-008, ENV-009 y ENV-010: todos
/// responden 201 con el folio de la solicitud (o 200 con el mismo folio si ya la tenían), en
/// <c>data.attributes.folioSolicitud</c> salvo el destino que indique otra respuesta, y 400 con sus motivos en <c>errors</c>: textos (<c>[ "..." ]</c>) o, con el
/// formato del contrato del hospital que usa Quirófano, objetos con su <c>detail</c>. Sin
/// respuesta, con otro código de error, fuera de tiempo o con un cuerpo que no sigue el contrato, el
/// destino no está disponible.
/// </summary>
internal sealed class EnvioReferencia(HttpClient http, ILogger logger, DestinoHttp destino)
{
    /// <summary>Separa los motivos cuando el destino rechaza la referencia por más de uno.</summary>
    private const string SeparadorMotivos = "; ";

    /// <summary>camelCase y catálogos como <c>PISO_HOSPITALARIO</c>. Un <c>null</c> donde el contrato no lo permite, o un campo que falta, es un cuerpo inválido.</summary>
    internal static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    /// <summary>Envía la referencia y lee el folio del destino en <c>data.attributes.folioSolicitud</c>.</summary>
    public Task<Resultado<string>> EnviarAsync<TCuerpo>(string ruta, TCuerpo cuerpo, string folio, CancellationToken cancellationToken) =>
        EnviarAsync<TCuerpo, RespuestaReferencia>(ruta, cuerpo, folio, cancellationToken);

    /// <summary>Envía la referencia y lee el folio del destino con la forma de respuesta <typeparamref name="TRespuesta"/>.</summary>
    public async Task<Resultado<string>> EnviarAsync<TCuerpo, TRespuesta>(string ruta, TCuerpo cuerpo, string folio, CancellationToken cancellationToken)
        where TRespuesta : IFolioDestino
    {
        try
        {
            using var respuesta = await http.PostAsJsonAsync(ruta, cuerpo, Opciones, cancellationToken);
            if (respuesta.StatusCode == HttpStatusCode.BadRequest)
            {
                var errores = await LeerCuerpoAsync<RespuestaErrores>(respuesta, cancellationToken);
                return Resultado<string>.Fallo(
                    TipoFalla.Validacion,
                    [string.Format(CultureInfo.InvariantCulture, MensajesError.ReferenciaRechazada, destino.Nombre, string.Join(SeparadorMotivos, errores.Errors.ConvertAll(Motivo)))]);
            }

            respuesta.EnsureSuccessStatusCode();
            var registrada = await LeerCuerpoAsync<TRespuesta>(respuesta, cancellationToken);
            return Resultado<string>.Exito(registrada.FolioSolicitud);
        }
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "{Destino} no recibió la referencia {Folio}.", destino.Nombre, folio);
            return Resultado<string>.Fallo(TipoFalla.ServicioExterno, [destino.NoDisponible]);
        }
    }

    /// <summary>
    /// El cuerpo de ENV-002, ENV-008 y ENV-009: la clave, el paciente, el servicio de origen, el motivo,
    /// el diagnóstico con su código y su descripción, la prioridad, el médico y la fecha en UTC con <c>Z</c>.
    /// </summary>
    public static CuerpoReferencia Cuerpo(ReferenciaEnviada referencia) => new(
        referencia.Clave,
        referencia.Consulta.ClavePaciente,
        ModuloHospital.ServicioOrigen,
        referencia.Referencia.Motivo,
        new DiagnosticoEnviado(referencia.Diagnostico.CodigoCie10, referencia.Diagnostico.Descripcion),
        referencia.Referencia.Prioridad,
        new MedicoQueRefiere(referencia.Consulta.NombreMedico, referencia.Consulta.CedulaMedico),
        referencia.ReferidaEn.UtcDateTime);

    /// <summary>Un motivo del rechazo: el texto, o el <c>detail</c> de un error con el formato del contrato del hospital.</summary>
    private static string? Motivo(JsonElement error) =>
        error.ValueKind == JsonValueKind.Object ? error.GetProperty("detail").GetString() : error.GetString();

    private static async Task<T> LeerCuerpoAsync<T>(HttpResponseMessage respuesta, CancellationToken cancellationToken) =>
        await respuesta.Content.ReadFromJsonAsync<T>(Opciones, cancellationToken)
            ?? throw new JsonException("El servicio destino respondió con un cuerpo nulo.");

    internal sealed record CuerpoReferencia(
        Guid Clave,
        Guid ClavePaciente,
        string ServicioOrigen,
        string Motivo,
        DiagnosticoEnviado Diagnostico,
        PrioridadReferencia Prioridad,
        MedicoQueRefiere Medico,
        DateTime FechaReferencia);

    internal sealed record DiagnosticoEnviado(string CodigoCie10, string Descripcion);

    internal sealed record MedicoQueRefiere(string Nombre, string CedulaProfesional);

    /// <summary>Respuesta 201 o 200 en <c>data.attributes</c>; el estado y la fecha no se usan.</summary>
    private sealed record RespuestaReferencia(RecursoReferencia Data) : IFolioDestino
    {
        public string FolioSolicitud => Data.Attributes.FolioSolicitud;
    }

    private sealed record RecursoReferencia(string Type, ReferenciaRegistrada Attributes);

    private sealed record ReferenciaRegistrada(string FolioSolicitud);

    private sealed record RespuestaErrores(List<JsonElement> Errors);
}
