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
/// Cliente de la API externa de Trabajo Social, según el contrato de ENV-001: un paciente en
/// <c>{ "data": { "type", "attributes" } }</c>, o 404 si no lo conoce. Recibe además las
/// canalizaciones (CU-18), según el contrato propuesto de ENV-002.
/// </summary>
public sealed class TrabajoSocialCliente(HttpClient http, ILogger<TrabajoSocialCliente> logger) : ITrabajoSocialCliente
{
    public const string RutaPacientes = "api/externa/v1/pacientes";
    public const string ParametroCurp = "curp";
    public const string RutaCanalizaciones = "api/externa/v1/canalizaciones";

    private static readonly DestinoHttp Destino = new("Trabajo Social", MensajesError.TrabajoSocialNoDisponible);

    /// <summary>
    /// camelCase, con el sexo como texto en MAYÚSCULAS (<c>HOMBRE</c>, <c>MUJER</c>). Un <c>null</c>
    /// donde el contrato no lo permite, o un campo que falta, es un cuerpo inválido.
    /// </summary>
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    public ServicioDestino Servicio => ServicioDestino.TrabajoSocial;

    public Task<Resultado<string>> ReferirAsync(ReferenciaEnviada referencia, CancellationToken cancellationToken) =>
        new EnvioReferencia(http, logger, Destino).EnviarAsync(RutaCanalizaciones, EnvioReferencia.Cuerpo(referencia), referencia.Folio, cancellationToken);

    public Task<Resultado<Paciente>> BuscarPorCurpAsync(string curp, CancellationToken cancellationToken) =>
        ObtenerAsync(QueryHelpers.AddQueryString(RutaPacientes, ParametroCurp, curp), MensajesError.PacienteNoEncontrado, cancellationToken);

    public Task<Resultado<Paciente>> ObtenerPorClaveAsync(Guid clave, CancellationToken cancellationToken) =>
        ObtenerAsync($"{RutaPacientes}/{clave}", MensajesError.PacienteNoRegistrado, cancellationToken);

    private async Task<Resultado<Paciente>> ObtenerAsync(string ruta, string noEncontrado, CancellationToken cancellationToken)
    {
        try
        {
            using var respuesta = await http.GetAsync(ruta, cancellationToken);
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return Resultado<Paciente>.Fallo(TipoFalla.NoEncontrado, [noEncontrado]);
            }

            respuesta.EnsureSuccessStatusCode();
            var cuerpo = await respuesta.Content.ReadFromJsonAsync<RespuestaPaciente>(Opciones, cancellationToken)
                ?? throw new JsonException("Trabajo Social respondió con un cuerpo nulo.");
            return Resultado<Paciente>.Exito(cuerpo.Data.Attributes);
        }
        // Sin respuesta, con un código de error, fuera de tiempo o con un cuerpo que no sigue el contrato.
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            // La CURP no va al log: es un dato personal.
            logger.LogWarning(error, "Trabajo Social no respondió la consulta de un paciente.");
            return Resultado<Paciente>.Fallo(TipoFalla.ServicioExterno, [MensajesError.TrabajoSocialNoDisponible]);
        }
    }

    /// <summary>Respuesta de ENV-001. Sus tipos no son genéricos, para que se respete la nulabilidad.</summary>
    private sealed record RespuestaPaciente(RecursoPaciente Data);

    private sealed record RecursoPaciente(string Type, Paciente Attributes);
}
