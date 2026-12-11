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
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Cliente de la API de Farmacia (ENV-004 y ENV-005), con las respuestas que Farmacia implementó:
/// FAR-1 regresa la lista de medicamentos dentro de un solo recurso,
/// <c>{ "data": { "type": "medicamentos", "attributes": [ ... ] } }</c>, con su concentración y
/// sus vías de administración; FAR-2 regresa la existencia de uno en
/// <c>{ "data": { "type", "attributes" } }</c> y FAR-3 recibe la receta.
/// </summary>
public sealed class FarmaciaCliente(HttpClient http, ILogger<FarmaciaCliente> logger) : IFarmaciaCliente
{
    public const string RutaMedicamentos = "api/medicamentos";
    public const string RutaExistencias = "api/existencias";
    public const string ParametroBusqueda = "busqueda";
    public const string ParametroClave = "claveMedicamento";
    public const string RutaRecetas = "api/recetas";
    public const string TipoReceta = "receta";

    /// <summary>Ningún caso de uso de Consulta Externa emite recetas de medicamentos controlados.</summary>
    public const string RecetaOrdinaria = "ORDINARIA";

    /// <summary>Ningún caso de uso de Consulta Externa valida alergias contra Expediente (pendiente de ENV-005).</summary>
    public const bool AlergiasValidadas = false;

    /// <summary>Separa los motivos cuando Farmacia rechaza la receta por más de uno.</summary>
    private const string SeparadorMotivos = "; ";

    /// <summary>Separa las vías de administración autorizadas de un medicamento.</summary>
    private const string SeparadorVias = ", ";

    /// <summary>camelCase, catálogos como <c>LISTA_PARA_RECOGER</c> y fechas sin zona. Un <c>null</c> donde el contrato no lo permite, o un campo que falta, es un cuerpo inválido.</summary>
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    public async Task<Resultado<List<Medicamento>>> BuscarMedicamentosAsync(string busqueda, CancellationToken cancellationToken)
    {
        try
        {
            var cuerpo = await LeerAsync<RespuestaMedicamentos>(
                QueryHelpers.AddQueryString(RutaMedicamentos, ParametroBusqueda, busqueda), cancellationToken);
            return Resultado<List<Medicamento>>.Exito(cuerpo.Data.Attributes.ConvertAll(Convertir));
        }
        // Sin respuesta, con un código de error, fuera de tiempo o con un cuerpo que no sigue el contrato.
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "Farmacia no respondió la búsqueda de medicamentos.");
            return Resultado<List<Medicamento>>.Fallo(TipoFalla.ServicioExterno, [MensajesError.FarmaciaNoDisponible]);
        }
    }

    public async Task<bool?> HayExistenciaAsync(string claveMedicamento, CancellationToken cancellationToken)
    {
        try
        {
            var cuerpo = await LeerAsync<RespuestaExistencia>(
                QueryHelpers.AddQueryString(RutaExistencias, ParametroClave, claveMedicamento), cancellationToken);
            return cuerpo.Data.Attributes.Disponible;
        }
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            // Sección 7 del contrato: en una consulta, el dato que falta se muestra como no disponible.
            logger.LogWarning(error, "Farmacia no respondió la existencia del medicamento {Clave}.", claveMedicamento);
            return null;
        }
    }

    public async Task<Resultado<RecetaRegistrada>> RegistrarRecetaAsync(RecetaFarmacia receta, CancellationToken cancellationToken)
    {
        try
        {
            using var respuesta = await http.PostAsJsonAsync(RutaRecetas, Solicitud(receta), Opciones, cancellationToken);
            if (respuesta.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound)
            {
                var errores = await LeerCuerpoAsync<RespuestaErrores>(respuesta, cancellationToken);
                var motivo = string.Join(SeparadorMotivos, errores.Errors.Select(error => error.Detail));
                return Resultado<RecetaRegistrada>.Fallo(
                    TipoFalla.Validacion, [string.Format(CultureInfo.InvariantCulture, MensajesError.RecetaRechazada, motivo)]);
            }

            respuesta.EnsureSuccessStatusCode();
            var cuerpo = await LeerCuerpoAsync<RespuestaReceta>(respuesta, cancellationToken);
            return Resultado<RecetaRegistrada>.Exito(new RecetaRegistrada(cuerpo.Data.Attributes.FolioReceta, cuerpo.Data.Attributes.Estado));
        }
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "Farmacia no recibió la receta {Folio}.", receta.Folio);
            return Resultado<RecetaRegistrada>.Fallo(TipoFalla.ServicioExterno, [MensajesError.FarmaciaNoDisponible]);
        }
    }

    /// <summary>La presentación lleva la concentración y las vías autorizadas van separadas por coma.</summary>
    private static Medicamento Convertir(MedicamentoDeFarmacia medicamento) => new(
        medicamento.ClaveMedicamento,
        medicamento.NombreGenerico,
        $"{medicamento.Presentacion} {medicamento.Concentracion}".Trim(),
        string.Join(SeparadorVias, medicamento.ViasAdministracion));

    private static SolicitudReceta Solicitud(RecetaFarmacia receta) => new(new RecursoReceta(TipoReceta, new RecetaEnviada
    {
        ModuloOrigen = ModuloHospital.Codigo,
        FolioReferencia = receta.Folio,
        PacienteUuid = receta.Consulta.ClavePaciente,
        MedicoPersonalUuid = receta.Consulta.ClaveMedico,
        CedulaMedico = receta.Consulta.CedulaMedico,
        TipoReceta = RecetaOrdinaria,
        AlergiasValidadasExpediente = AlergiasValidadas,
        FechaEmision = receta.EmitidaLocal,
        Partidas = receta.Partidas.ConvertAll(partida => new PartidaEnviada(
            partida.ClaveMedicamento, partida.Dosis, partida.ViaAdministracion, partida.FrecuenciaHoras, partida.DuracionDias, partida.Cantidad)),
    }));

    private async Task<T> LeerAsync<T>(string ruta, CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(ruta, cancellationToken);
        respuesta.EnsureSuccessStatusCode();
        return await LeerCuerpoAsync<T>(respuesta, cancellationToken);
    }

    private static async Task<T> LeerCuerpoAsync<T>(HttpResponseMessage respuesta, CancellationToken cancellationToken) =>
        await respuesta.Content.ReadFromJsonAsync<T>(Opciones, cancellationToken)
            ?? throw new JsonException("Farmacia respondió con un cuerpo nulo.");

    /// <summary>Respuesta de FAR-1. Sus tipos no son genéricos, para que se respete la nulabilidad.</summary>
    private sealed record RespuestaMedicamentos(RecursoMedicamentos Data);

    private sealed record RecursoMedicamentos(string Type, List<MedicamentoDeFarmacia> Attributes);

    private sealed record MedicamentoDeFarmacia(
        string ClaveMedicamento, string NombreGenerico, string Concentracion, string Presentacion, List<string> ViasAdministracion);

    /// <summary>Respuesta de FAR-2.</summary>
    private sealed record RespuestaExistencia(RecursoExistencia Data);

    private sealed record RecursoExistencia(string Type, Existencia Attributes);

    private sealed record Existencia(string ClaveMedicamento, bool Disponible, int CantidadDisponible);

    /// <summary>Solicitud de FAR-3.</summary>
    private sealed record SolicitudReceta(RecursoReceta Data);

    private sealed record RecursoReceta(string Type, RecetaEnviada Attributes);

    private sealed class RecetaEnviada
    {
        public string ModuloOrigen { get; init; } = string.Empty;

        public string FolioReferencia { get; init; } = string.Empty;

        public Guid PacienteUuid { get; init; }

        public Guid MedicoPersonalUuid { get; init; }

        public string CedulaMedico { get; init; } = string.Empty;

        public string TipoReceta { get; init; } = string.Empty;

        public bool AlergiasValidadasExpediente { get; init; }

        public DateTime FechaEmision { get; init; }

        public List<PartidaEnviada> Partidas { get; init; } = [];
    }

    private sealed record PartidaEnviada(
        string ClaveMedicamento,
        string Dosis,
        ViaAdministracion ViaAdministracion,
        int FrecuenciaHoras,
        int DuracionDias,
        int CantidadSolicitada);

    /// <summary>Respuesta 201 o 200 de FAR-3; los vales y las observaciones no se usan.</summary>
    private sealed record RespuestaReceta(RecursoRecetaRegistrada Data);

    private sealed record RecursoRecetaRegistrada(string Type, RecetaDeFarmacia Attributes);

    private sealed record RecetaDeFarmacia(string FolioReceta, EstadoReceta Estado);

    /// <summary>Errores de FAR-3 cuando rechaza la receta; el motivo está en <c>detail</c>.</summary>
    private sealed record RespuestaErrores(List<ErrorFarmacia> Errors);

    private sealed record ErrorFarmacia(string Detail);
}
