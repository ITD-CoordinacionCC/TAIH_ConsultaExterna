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
/// Cliente de la API de Imagenología (ENV-006 y ENV-007), con la API que Imagenología implementó.
/// <c>POST api/solicitudes</c> recibe <c>{ "data": { "type": "solicitudEstudio", "attributes" } }</c>
/// con la clave del estudio como <c>claveOrigen</c>, que evita duplicados; el estudio de su catálogo
/// (<c>RADIOGRAFIA</c>, <c>ULTRASONIDO</c>, <c>TOMOGRAFIA</c> o <c>RESONANCIA</c>); la prioridad
/// <c>NORMAL</c> o <c>URGENTE</c>, y la región, la justificación y el médico en las indicaciones.
/// Responde 201 con el folio, o 200 con el mismo folio si ya tenía la clave, y 400 con
/// <c>{ "error": "..." }</c> si la rechaza. <c>GET api/solicitudes/{folio}</c> regresa el estado, la
/// programación, la realización y el informe, sin el nombre ni la cédula del radiólogo.
/// </summary>
public sealed class ImagenologiaCliente(HttpClient http, ILogger<ImagenologiaCliente> logger) : IImagenologiaCliente
{
    public const string RutaSolicitudes = "api/solicitudes";
    public const string TipoSolicitud = "solicitudEstudio";

    /// <summary><c>{0}</c> es la región, <c>{1}</c> la justificación, <c>{2}</c> el médico y <c>{3}</c> su cédula.</summary>
    public const string FormatoIndicaciones = "{0}: {1}. Solicita {2}, cédula {3}.";

    /// <summary>Prioridades de Imagenología: la preferente se atiende como urgente.</summary>
    private static readonly Dictionary<PrioridadEstudio, string> Prioridades = new()
    {
        [PrioridadEstudio.Ordinaria] = "NORMAL",
        [PrioridadEstudio.Preferente] = "URGENTE",
    };

    /// <summary>Estados de Imagenología: el estudio informado es el interpretado de Consulta Externa.</summary>
    private static readonly Dictionary<EstadoDeImagenologia, EstadoEstudio> Estados = new()
    {
        [EstadoDeImagenologia.Solicitada] = EstadoEstudio.Solicitada,
        [EstadoDeImagenologia.Rechazada] = EstadoEstudio.Rechazada,
        [EstadoDeImagenologia.Programada] = EstadoEstudio.Programada,
        [EstadoDeImagenologia.EnSala] = EstadoEstudio.EnSala,
        [EstadoDeImagenologia.Realizada] = EstadoEstudio.Realizada,
        [EstadoDeImagenologia.Informada] = EstadoEstudio.Interpretada,
        [EstadoDeImagenologia.Cancelada] = EstadoEstudio.Cancelada,
    };

    /// <summary>camelCase y catálogos como <c>EN_SALA</c>. Un <c>null</c> donde el contrato no lo permite, o un campo que falta, es un cuerpo inválido.</summary>
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    private enum EstadoDeImagenologia
    {
        Solicitada,
        Rechazada,
        Programada,
        EnSala,
        Realizada,
        Informada,
        Cancelada,
    }

    public async Task<Resultado<string>> SolicitarEstudioAsync(EstudioImagenologia estudio, CancellationToken cancellationToken)
    {
        try
        {
            using var respuesta = await http.PostAsJsonAsync(RutaSolicitudes, Solicitud(estudio), Opciones, cancellationToken);
            if (respuesta.StatusCode == HttpStatusCode.BadRequest)
            {
                var rechazo = await LeerCuerpoAsync<RespuestaError>(respuesta, cancellationToken);
                return Resultado<string>.Fallo(
                    TipoFalla.Validacion,
                    [string.Format(CultureInfo.InvariantCulture, MensajesError.EstudioRechazado, rechazo.Error)]);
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
                Estados[estudio.Estado],
                estudio.Programacion?.Inicio,
                estudio.Realizacion?.RealizadoEn,
                estudio.Informe is { } informe ? new InformeEstudio(informe.Texto, informe.Conclusion, informe.FechaInforme) : null));
        }
        // Sin respuesta, con un código de error (también 404: el folio lo dio Imagenología), fuera de tiempo o con un cuerpo que no sigue el contrato.
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "Imagenología no informó el estudio {Folio}.", folio);
            return Resultado<ResultadoImagenologia>.Fallo(TipoFalla.ServicioExterno, [MensajesError.ImagenologiaNoDisponible]);
        }
    }

    private static SolicitudEnviada Solicitud(EstudioImagenologia solicitud) => new(new RecursoEnviado(TipoSolicitud, new AtributosEnviados(
        ModuloHospital.Codigo,
        solicitud.Clave,
        solicitud.Clave.ToString(),
        solicitud.Consulta.ClavePaciente,
        solicitud.Estudio.TipoEstudio,
        Prioridades[solicitud.Estudio.Prioridad],
        solicitud.Consulta.ClaveMedico,
        string.Format(
            CultureInfo.InvariantCulture,
            FormatoIndicaciones,
            solicitud.Estudio.RegionAnatomica,
            solicitud.Estudio.JustificacionClinica,
            solicitud.Consulta.NombreMedico,
            solicitud.Consulta.CedulaMedico))));

    private static async Task<T> LeerCuerpoAsync<T>(HttpResponseMessage respuesta, CancellationToken cancellationToken) =>
        await respuesta.Content.ReadFromJsonAsync<T>(Opciones, cancellationToken)
            ?? throw new JsonException("Imagenología respondió con un cuerpo nulo.");

    /// <summary>Solicitud de ENV-006, como la recibe Imagenología.</summary>
    private sealed record SolicitudEnviada(RecursoEnviado Data);

    private sealed record RecursoEnviado(string Type, AtributosEnviados Attributes);

    private sealed record AtributosEnviados(
        string ModuloOrigen,
        Guid ClaveOrigen,
        string FolioReferencia,
        Guid PacienteUuid,
        TipoEstudio Estudio,
        string Prioridad,
        Guid MedicoSolicitanteUuid,
        string Indicaciones);

    /// <summary>Respuesta 201 o 200 de ENV-006; el estado no se usa.</summary>
    private sealed record RespuestaSolicitud(RecursoSolicitud Data);

    private sealed record RecursoSolicitud(string Type, SolicitudRegistrada Attributes);

    private sealed record SolicitudRegistrada(string FolioSolicitud);

    /// <summary>Respuesta 200 de ENV-007; lo que no se muestra no se lee.</summary>
    private sealed record RespuestaEstudio(RecursoEstudio Data);

    private sealed record RecursoEstudio(string Type, EstudioDeImagenologia Attributes);

    private sealed record EstudioDeImagenologia(
        EstadoDeImagenologia Estado,
        Programacion? Programacion,
        Realizacion? Realizacion,
        InformeDeImagenologia? Informe);

    private sealed record Programacion(DateTimeOffset Inicio);

    private sealed record Realizacion(DateTimeOffset RealizadoEn);

    private sealed record InformeDeImagenologia(string Texto, string Conclusion, DateTimeOffset FechaInforme);

    /// <summary>Error de Imagenología cuando rechaza la solicitud.</summary>
    private sealed record RespuestaError(string Error);
}
