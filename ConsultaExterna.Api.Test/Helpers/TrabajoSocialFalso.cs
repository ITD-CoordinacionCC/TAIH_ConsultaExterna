using System.Net;
using System.Net.Http.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Sustituye a Trabajo Social en las pruebas y responde según el contrato de ENV-001. Si la
/// solicitud no lleva el token de servicio de Consulta Externa firmado con la llave común,
/// responde 401 como lo haría el módulo real.
/// </summary>
public sealed class TrabajoSocialFalso : HttpMessageHandler
{
    public const string Url = "http://trabajo-social.pruebas/";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!await EsTokenDeServicioAsync(request))
        {
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        // Las canalizaciones (ENV-002) responden como los demás servicios destino de las referencias.
        if (request.Method == HttpMethod.Post)
        {
            return await ReferenciasFalso.ResponderAsync(request, ReferenciasFalso.PrefijoTrabajoSocial, cancellationToken);
        }

        var curp = Curp(request.RequestUri!);
        switch (curp)
        {
            case PacientesPrueba.CurpConError:
                return new HttpResponseMessage(HttpStatusCode.InternalServerError);
            case PacientesPrueba.CurpSinConexion:
                throw new HttpRequestException("No se pudo conectar con Trabajo Social.");
            case PacientesPrueba.CurpSinRespuesta:
                // Nunca responde: lo corta el tiempo de espera del cliente.
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                break;
            case PacientesPrueba.CurpRespuestaInvalida:
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{ \"data\": ") };
            case PacientesPrueba.CurpCuerpoNulo:
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("null") };
        }

        return PacientesPrueba.Registrados.TryGetValue(curp, out var paciente)
            ? new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { data = new { type = "paciente", attributes = paciente } }),
            }
            : new HttpResponseMessage(HttpStatusCode.NotFound);
    }

    /// <summary>Token de la cuenta de servicio de Consulta Externa, como lo exige el contrato.</summary>
    public static async Task<bool> EsTokenDeServicioAsync(HttpRequestMessage request)
    {
        var validacion = await TokenHospital.ValidarAsync(request.Headers.Authorization?.Parameter);
        return validacion.IsValid
            && Equals(validacion.Claims[ClaimsToken.Sujeto], ModuloHospital.ClientId)
            && Equals(validacion.Claims[ClaimsToken.Rol], Roles.Servicio)
            && Equals(validacion.Claims[ClaimsToken.Modulo], ModuloHospital.Codigo);
    }

    /// <summary>
    /// La CURP del query string en la búsqueda por CURP; en la búsqueda por clave
    /// (<c>/pacientes/{clave}</c>), la CURP que le corresponde, o vacía si no la conoce.
    /// </summary>
    private static string Curp(Uri uri)
    {
        var segmento = uri.Segments[^1];
        return Guid.TryParse(segmento, out _)
            ? PacientesPrueba.PorClave.GetValueOrDefault(segmento, string.Empty)
            : QueryHelpers.ParseQuery(uri.Query)["curp"].ToString();
    }
}
