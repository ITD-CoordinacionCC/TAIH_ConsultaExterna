using System.Globalization;
using System.Text.Json;
using ConsultaExterna.Api.Test.BaseDatos;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Solicitud de cita de Piso Hospitalario (REC-003) en el sobre <c>data.attributes</c>, con los mismos
/// campos que manda su CU 47. Un texto vacío no se envía, un motivo <c>#N</c> son N letras y la
/// referencia <c>sin-data</c> manda un cuerpo vacío.
/// </summary>
public sealed record SolicitudCitaExterna(string FolioReferencia, string Paciente, string Especialidad, string FechaSugerida, string Motivo)
{
    public const string SinData = "sin-data";

    public object Cuerpo() => FolioReferencia == SinData
        ? new { }
        : new
        {
            data = new
            {
                type = "solicitudCita",
                attributes = new
                {
                    moduloOrigen = SolicitudesPrueba.ModuloOrigen,
                    folioReferencia = FolioReferencia,
                    pacienteUuid = Paciente.Length == 0 ? (Guid?)null : Guid.Parse(Paciente),
                    medicoSolicitanteUuid = Guid.Parse("019b0a3c-0000-7000-8000-00000000abcd"),
                    especialidad = Especialidad,
                    fechaSugerida = FechaSugerida,
                    motivo = Motivo.StartsWith('#') ? new string('x', int.Parse(Motivo[1..], CultureInfo.InvariantCulture)) : Motivo,
                },
            },
        };

    /// <summary>"folio ESTADO fechaCita" de la solicitud ("-" sin fecha), o los errores unidos con " ".</summary>
    public static string Resumir(JsonDocument json)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var solicitud = ApiCliente.Atributos(json);
        var fecha = solicitud.GetProperty("fechaCita");
        return $"{solicitud.GetProperty("folioSolicitud").GetString()} {solicitud.GetProperty("estado").GetString()} " +
            (fecha.ValueKind == JsonValueKind.Null ? "-" : fecha.GetString());
    }
}
