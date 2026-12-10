using System.Globalization;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using System.Text.Json.Serialization;
using ConsultaExterna.Api.Domain.dtos.responses;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Api.Configuracion;

public static class ConfiguracionControladores
{
    /// <summary>
    /// JSON en camelCase, enums como texto en MAYÚSCULAS y errores de modelo con el formato común; un
    /// valor que no se puede convertir (una página que no es número) responde con el mensaje común.
    /// </summary>
    public static IServiceCollection AgregarControladores(this IServiceCollection services)
    {
        services.AddControllers(opciones => opciones.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
                (_, campo) => string.Format(CultureInfo.InvariantCulture, MensajesError.ValorInvalido, campo)))
            .AddJsonOptions(opciones =>
                opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)))
            .ConfigureApiBehaviorOptions(opciones =>
                opciones.InvalidModelStateResponseFactory = contexto => new BadRequestObjectResult(
                    new RespuestaErrores(contexto.ModelState.Values
                        .SelectMany(entrada => entrada.Errors)
                        .Select(error => error.ErrorMessage)
                        .ToList())));

        return services;
    }
}
