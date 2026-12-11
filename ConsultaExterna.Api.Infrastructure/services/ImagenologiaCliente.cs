using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Cliente de la API de Imagenología, según los contratos propuestos de ENV-006 y ENV-007. La
/// solicitud viaja con la clave que genera Consulta Externa, los catálogos en mayúsculas con guion
/// bajo y la fecha en UTC con <c>Z</c>; responde 201 con el folio de la solicitud, o 200 con el mismo
/// folio si ya tenía la clave, y 400 con <c>{ "errors": [ "..." ] }</c> si la rechaza. La consulta por
/// folio regresa el estado, las fechas y el informe del estudio.
/// </summary>
public sealed class ImagenologiaCliente(HttpClient http, ILogger<ImagenologiaCliente> logger) : IImagenologiaCliente
{
    public const string RutaSolicitudes = "api/externa/v1/solicitudes-estudio";

    /// <summary>Separa los motivos cuando Imagenología rechaza la solicitud por más de uno.</summary>
    private const string SeparadorMotivos = "; ";

    /// <summary>camelCase y catálogos como <c>RADIOGRAFIA</c>. Un <c>null</c> donde el contrato no lo permite, o un campo que falta, es un cuerpo inválido.</summary>
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    public async Task<Resultado<string>> SolicitarEstudioAsync(EstudioImagenologia estudio, CancellationToken cancellationToken)
    {
        try
        {
            using var respuesta = await http.PostAsJsonAsync(RutaSolicitudes, Solicitud(estudio), Opciones, cancellationToken);
            if (respuesta.StatusCode == HttpStatusCode.BadRequest)
            {
                var errores = await LeerCuerpoAsync<RespuestaErrores>(respuesta, cancellationToken);
                return Resultado<string>.Fallo(
                    TipoFalla.Validacion,
                    [string.Format(CultureInfo.InvariantCulture, MensajesError.EstudioRechazado, string.Join(SeparadorMotivos, errores.Errors))]);
            }

            respuesta.EnsureSuccessStatusCode();
            var cuerpo = await LeerCuerpoAsync<RespuestaSolicitud>(respuesta, cancellationToken);
            return Resultado<string>.Exito(cuerpo.Data.Attributes.FolioSolicitud);
        }
        // Sin respuesta, con un código de error, fuera de tiempo o con un cuerpo que no sigue el contrato.
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "Imagenología no recibió la solicitud de estudio {Clave}.", estudio.Clave);
            return Resultado<string>.Fallo(TipoFalla.ServicioExterno, [MensajesError.ImagenologiaNoDisponible]);
        }
    }

    public async Task<Resultado<ResultadoImagenologia>> ConsultarEstudioAsync(string folio, CancellationToken cancellationToken)
    {
        try
        {
            using var respuesta = await http.GetAsync($"{RutaSolicitudes}/{Uri.EscapeDataString(folio)}", cancellationToken);
            respuesta.EnsureSuccessStatusCode();
            var estudio = (await LeerCuerpoAsync<RespuestaEstudio>(respuesta, cancellationToken)).Data.Attributes;
            return Resultado<ResultadoImagenologia>.Exito(new ResultadoImagenologia(
                estudio.Estado,
                estudio.FechaProgramada,
                estudio.FechaRealizacion,
                estudio.Informe is { } informe
                    ? new InformeEstudio(
                        informe.Hallazgos, informe.Conclusion, informe.Radiologo.Nombre, informe.Radiologo.CedulaProfesional, informe.FechaInterpretacion)
                    : null));
        }
        // Sin respuesta, con un código de error (también 404: el folio lo dio Imagenología), fuera de tiempo o con un cuerpo que no sigue el contrato.
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "Imagenología no informó el estudio {Folio}.", folio);
            return Resultado<ResultadoImagenologia>.Fallo(TipoFalla.ServicioExterno, [MensajesError.ImagenologiaNoDisponible]);
        }
    }

    /// <summary>La fecha va como <see cref="DateTime"/> UTC para que se escriba con <c>Z</c>.</summary>
    private static SolicitudEnviada Solicitud(EstudioImagenologia solicitud) => new(
        solicitud.Clave,
        solicitud.Consulta.ClavePaciente,
        ModuloHospital.ServicioOrigen,
        solicitud.Estudio.TipoEstudio,
        solicitud.Estudio.RegionAnatomica,
        solicitud.Estudio.JustificacionClinica,
        solicitud.Estudio.Prioridad,
        new MedicoSolicitante(solicitud.Consulta.NombreMedico, solicitud.Consulta.CedulaMedico),
        solicitud.SolicitadaEn.UtcDateTime);

    private static async Task<T> LeerCuerpoAsync<T>(HttpResponseMessage respuesta, CancellationToken cancellationToken) =>
        await respuesta.Content.ReadFromJsonAsync<T>(Opciones, cancellationToken)
            ?? throw new JsonException("Imagenología respondió con un cuerpo nulo.");

    /// <summary>Solicitud de ENV-006.</summary>
    private sealed record SolicitudEnviada(
        Guid Clave,
        Guid ClavePaciente,
        string ServicioOrigen,
        TipoEstudio TipoEstudio,
        string RegionAnatomica,
        string JustificacionClinica,
        PrioridadEstudio Prioridad,
        MedicoSolicitante Medico,
        DateTime FechaSolicitud);

    private sealed record MedicoSolicitante(string Nombre, string CedulaProfesional);

    /// <summary>Respuesta 201 o 200 de ENV-006; el estado y la fecha no se usan.</summary>
    private sealed record RespuestaSolicitud(RecursoSolicitud Data);

    private sealed record RecursoSolicitud(string Type, SolicitudRegistrada Attributes);

    private sealed record SolicitudRegistrada(string FolioSolicitud);

    /// <summary>Respuesta 200 de ENV-007; el folio no se usa.</summary>
    private sealed record RespuestaEstudio(RecursoEstudio Data);

    private sealed record RecursoEstudio(string Type, EstudioDeImagenologia Attributes);

    private sealed record EstudioDeImagenologia(
        EstadoEstudio Estado,
        DateTimeOffset? FechaProgramada,
        DateTimeOffset? FechaRealizacion,
        InformeDeImagenologia? Informe);

    private sealed record InformeDeImagenologia(string Hallazgos, string Conclusion, Radiologo Radiologo, DateTimeOffset FechaInterpretacion);

    private sealed record Radiologo(string Nombre, string CedulaProfesional);

    /// <summary>Errores de ENV-006 cuando rechaza la solicitud, con el formato común.</summary>
    private sealed record RespuestaErrores(List<string> Errors);
}
