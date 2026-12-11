using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Cliente de la API de Expediente Clínico, según el contrato acordado de ENV-003: la nota viaja como
/// documento clínico en <c>{ "data": { "type", "attributes" } }</c>, con fechas locales sin zona y
/// los catálogos en mayúsculas con guion bajo. Responde 201 con el folio del documento, o 200 con
/// el mismo folio si ya tenía la nota.
/// </summary>
public sealed class ExpedienteCliente(HttpClient http, ILogger<ExpedienteCliente> logger) : IExpedienteCliente
{
    public const string RutaDocumentos = "api/documentos-clinicos";
    public const string TipoRecurso = "documentoClinico";
    public const string TipoDocumento = "NOTA_MEDICA";
    public const string TipoNota = "CONSULTA";

    /// <summary>Frecuencia de una partida como la propone ENV-003: <c>{0}</c> es el número de horas.</summary>
    public const string FrecuenciaEnHoras = "Cada {0} horas";
    public const string FrecuenciaCadaHora = "Cada hora";

    /// <summary>camelCase, catálogos como <c>PRIMERA_VEZ</c> y fechas sin zona (<see cref="DateTime"/> sin <c>Kind</c>).</summary>
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    /// <summary>Respuestas de Expediente que rechazan la nota por el paciente; cualquier otro error es una falla del módulo.</summary>
    private static readonly Dictionary<HttpStatusCode, string> Rechazos = new()
    {
        [HttpStatusCode.NotFound] = MensajesError.PacienteSinExpediente,
        [HttpStatusCode.Conflict] = MensajesError.PacienteFallecido,
    };

    public async Task<Resultado<string>> RegistrarNotaAsync(NotaExpediente nota, CancellationToken cancellationToken)
    {
        try
        {
            using var respuesta = await http.PostAsJsonAsync(RutaDocumentos, Solicitud(nota), Opciones, cancellationToken);
            if (Rechazos.TryGetValue(respuesta.StatusCode, out var rechazo))
            {
                return Resultado<string>.Fallo(TipoFalla.Validacion, [rechazo]);
            }

            respuesta.EnsureSuccessStatusCode();
            var cuerpo = await respuesta.Content.ReadFromJsonAsync<RespuestaDocumento>(Opciones, cancellationToken)
                ?? throw new JsonException("Expediente Clínico respondió con un cuerpo nulo.");
            return Resultado<string>.Exito(cuerpo.Data.Attributes.FolioDocumento);
        }
        // Sin respuesta, con un código de error, fuera de tiempo o con un cuerpo que no sigue el contrato.
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "Expediente Clínico no recibió la nota {Folio}.", nota.Consulta.FolioNota);
            return Resultado<string>.Fallo(TipoFalla.ServicioExterno, [MensajesError.ExpedienteNoDisponible]);
        }
    }

    private static SolicitudDocumento Solicitud(NotaExpediente nota)
    {
        var consulta = nota.Consulta;
        var valoracion = consulta.Valoracion;
        return new SolicitudDocumento(new RecursoDocumento(TipoRecurso, new DocumentoClinico
        {
            ModuloOrigen = ModuloHospital.Codigo,
            FolioReferencia = consulta.FolioNota,
            PacienteUuid = consulta.ClavePaciente,
            TipoDocumento = TipoDocumento,
            TipoNota = TipoNota,
            AutorPersonalUuid = consulta.ClaveMedico,
            FechaHora = nota.CierreLocal,
            Contenido = new ContenidoNota
            {
                FechaInicio = nota.InicioLocal,
                TipoConsulta = valoracion.Tipo,
                Especialidad = consulta.Especialidad,
                MotivoConsulta = valoracion.MotivoConsulta,
                PadecimientoActual = valoracion.PadecimientoActual,
                SignosVitales = valoracion.Signos,
                ExploracionFisica = valoracion.ExploracionFisica,
                Diagnosticos = consulta.Diagnosticos,
                NotaEvolucion = consulta.NotaEvolucion,
                AccionesPreventivas = consulta.AccionesPreventivas,
                Receta = consulta.Receta is { } receta
                    ? new RecetaContenido(receta.Folio, receta.Partidas.ConvertAll(APartida))
                    : null,
                EstudiosSolicitados = consulta.Estudios,
                Referencias = consulta.Referencias,
                PlanManejo = nota.PlanManejo,
            },
        }));
    }

    /// <summary>Partida de la receta con la frecuencia en texto y la clave como <c>claveCuadroBasico</c>, como pide ENV-003.</summary>
    private static PartidaContenido APartida(NuevaPartida partida) => new(
        partida.ClaveMedicamento,
        partida.Dosis,
        partida.ViaAdministracion,
        partida.FrecuenciaHoras == Limites.FrecuenciaHorasMinima
            ? FrecuenciaCadaHora
            : string.Format(CultureInfo.InvariantCulture, FrecuenciaEnHoras, partida.FrecuenciaHoras),
        partida.DuracionDias,
        partida.Cantidad);

    private sealed record RecetaContenido(string Folio, List<PartidaContenido> Partidas);

    private sealed record PartidaContenido(
        string ClaveCuadroBasico,
        string Dosis,
        Domain.Enums.ViaAdministracion ViaAdministracion,
        string Frecuencia,
        int DuracionDias,
        int Cantidad);

    private sealed record SolicitudDocumento(RecursoDocumento Data);

    private sealed record RecursoDocumento(string Type, DocumentoClinico Attributes);

    private sealed class DocumentoClinico
    {
        public string ModuloOrigen { get; init; } = string.Empty;

        public string FolioReferencia { get; init; } = string.Empty;

        public Guid PacienteUuid { get; init; }

        public string TipoDocumento { get; init; } = string.Empty;

        public string TipoNota { get; init; } = string.Empty;

        public Guid AutorPersonalUuid { get; init; }

        public DateTime FechaHora { get; init; }

        public ContenidoNota Contenido { get; init; } = null!;
    }

    /// <summary>
    /// Contenido de la nota. Las referencias las agrega el CU-18; mientras no exista, viajan vacías como
    /// pide el contrato.
    /// </summary>
    private sealed class ContenidoNota
    {
        public DateTime FechaInicio { get; init; }

        public Domain.Enums.TipoConsulta TipoConsulta { get; init; }

        public string Especialidad { get; init; } = string.Empty;

        public string MotivoConsulta { get; init; } = string.Empty;

        public string PadecimientoActual { get; init; } = string.Empty;

        public SignosVitales SignosVitales { get; init; } = null!;

        public string ExploracionFisica { get; init; } = string.Empty;

        public List<DiagnosticoNota> Diagnosticos { get; init; } = [];

        public EvolucionNota? NotaEvolucion { get; init; }

        public List<AccionPreventivaNota> AccionesPreventivas { get; init; } = [];

        public RecetaContenido? Receta { get; init; }

        public List<EstudioNota> EstudiosSolicitados { get; init; } = [];

        public List<ReferenciaNota> Referencias { get; init; } = [];

        public string PlanManejo { get; init; } = string.Empty;
    }

    /// <summary>Respuesta 201 o 200 de Expediente. Sus tipos no son genéricos, para que se respete la nulabilidad.</summary>
    private sealed record RespuestaDocumento(RecursoRespuesta Data);

    private sealed record RecursoRespuesta(string Type, DocumentoRegistrado Attributes);

    private sealed record DocumentoRegistrado(string FolioDocumento, string Estado, DateTime FechaRegistro);
}
