using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Cliente de la API externa de Trabajo Social, según el contrato de ENV-001: un paciente en
/// <c>{ "data": { "type", "attributes" } }</c>, o 404 si no lo conoce.
/// </summary>
public sealed class TrabajoSocialCliente(HttpClient http, ILogger<TrabajoSocialCliente> logger) : ITrabajoSocialCliente
{
    public const string RutaPacientes = "api/externa/v1/pacientes";
    public const string ParametroCurp = "curp";

    /// <summary>camelCase, con el sexo como texto en MAYÚSCULAS (<c>HOMBRE</c>, <c>MUJER</c>).</summary>
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) },
    };

    public async Task<Resultado<Paciente>> BuscarPorCurpAsync(string curp, CancellationToken cancellationToken)
    {
        try
        {
            using var respuesta = await http.GetAsync(QueryHelpers.AddQueryString(RutaPacientes, ParametroCurp, curp), cancellationToken);
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return Resultado<Paciente>.Fallo(TipoFalla.NoEncontrado, [MensajesError.PacienteNoEncontrado]);
            }

            respuesta.EnsureSuccessStatusCode();
            var cuerpo = await respuesta.Content.ReadFromJsonAsync<Respuesta<Paciente>>(Opciones, cancellationToken);
            return Resultado<Paciente>.Exito(cuerpo!.Data.Attributes);
        }
        // Sin respuesta, con un código de error, fuera de tiempo o con un cuerpo que no sigue el contrato.
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            // La CURP no va al log: es un dato personal.
            logger.LogWarning(error, "Trabajo Social no respondió la búsqueda de un paciente.");
            return Resultado<Paciente>.Fallo(TipoFalla.ServicioExterno, [MensajesError.TrabajoSocialNoDisponible]);
        }
    }
}
