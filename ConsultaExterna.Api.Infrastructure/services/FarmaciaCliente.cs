using System.Net.Http.Json;
using System.Text.Json;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Cliente de la API de Farmacia, según ENV-004: FAR-1 regresa los medicamentos en
/// <c>{ "data": [ { "type", "attributes" } ] }</c> y FAR-2 la existencia de uno en
/// <c>{ "data": { "type", "attributes" } }</c>. Farmacia no ha compartido su JSON: este es el
/// supuesto registrado en ENV-004.
/// </summary>
public sealed class FarmaciaCliente(HttpClient http, ILogger<FarmaciaCliente> logger) : IFarmaciaCliente
{
    public const string RutaMedicamentos = "api/medicamentos";
    public const string RutaExistencias = "api/existencias";
    public const string ParametroBusqueda = "busqueda";
    public const string ParametroClave = "claveMedicamento";

    /// <summary>camelCase. Un <c>null</c> donde el contrato no lo permite, o un campo que falta, es un cuerpo inválido.</summary>
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    public async Task<Resultado<List<Medicamento>>> BuscarMedicamentosAsync(string busqueda, CancellationToken cancellationToken)
    {
        try
        {
            var cuerpo = await LeerAsync<RespuestaMedicamentos>(
                QueryHelpers.AddQueryString(RutaMedicamentos, ParametroBusqueda, busqueda), cancellationToken);
            return Resultado<List<Medicamento>>.Exito(cuerpo.Data.ConvertAll(recurso => recurso.Attributes));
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

    private async Task<T> LeerAsync<T>(string ruta, CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(ruta, cancellationToken);
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<T>(Opciones, cancellationToken)
            ?? throw new JsonException("Farmacia respondió con un cuerpo nulo.");
    }

    /// <summary>Respuesta de FAR-1. Sus tipos no son genéricos, para que se respete la nulabilidad.</summary>
    private sealed record RespuestaMedicamentos(List<RecursoMedicamento> Data);

    private sealed record RecursoMedicamento(string Type, Medicamento Attributes);

    /// <summary>Respuesta de FAR-2.</summary>
    private sealed record RespuestaExistencia(RecursoExistencia Data);

    private sealed record RecursoExistencia(string Type, Existencia Attributes);

    private sealed record Existencia(string ClaveMedicamento, bool Disponible, int CantidadDisponible);
}
