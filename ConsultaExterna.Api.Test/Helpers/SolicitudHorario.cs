using System.Globalization;
using System.Text.Json;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>Horario de prueba escrito en una línea: <c>Médico|Consultorio|fecha|inicio|fin|duración</c>.</summary>
public sealed class SolicitudHorario
{
    public required string Medico { get; init; }

    public required string Consultorio { get; init; }

    public DateOnly Fecha { get; init; }

    public required string HoraInicio { get; init; }

    public required string HoraFin { get; init; }

    public int DuracionMinutos { get; init; }

    public static SolicitudHorario Desde(string texto)
    {
        var partes = texto.Split('|');
        return new SolicitudHorario
        {
            Medico = partes[0],
            Consultorio = partes[1],
            Fecha = DateOnly.Parse(partes[2], CultureInfo.InvariantCulture),
            HoraInicio = partes[3],
            HoraFin = partes[4],
            DuracionMinutos = int.Parse(partes[5], CultureInfo.InvariantCulture),
        };
    }

    /// <summary>Cuerpo de la solicitud. Un nombre que no está en el catálogo viaja con una clave que no existe.</summary>
    public object Cuerpo(Dictionary<string, Guid> medicos, Dictionary<string, Guid> consultorios) => new
    {
        claveMedico = medicos.GetValueOrDefault(Medico),
        claveConsultorio = consultorios.GetValueOrDefault(Consultorio),
        fecha = Fecha,
        horaInicio = HoraInicio,
        horaFin = HoraFin,
        duracionMinutos = DuracionMinutos,
    };

    /// <summary>
    /// Resume la respuesta: "médico · consultorio · N espacios" si se programó, o sus errores.
    /// Regresa también los espacios generados, que son 0 en un rechazo.
    /// </summary>
    public static (string Resumen, int Espacios) Resumir(JsonDocument json) =>
        json.RootElement.TryGetProperty("errors", out var errores)
            ? (string.Join(" ", errores.EnumerateArray().Select(error => error.GetString())), 0)
            : ResumirHorario(json.RootElement.GetProperty("data").GetProperty("attributes"));

    private static (string Resumen, int Espacios) ResumirHorario(JsonElement horario)
    {
        var espacios = horario.GetProperty("espaciosGenerados").GetInt32();
        var resumen = $"{horario.GetProperty("medico").GetProperty("nombre").GetString()} · " +
            $"{horario.GetProperty("consultorio").GetProperty("nombre").GetString()} · " +
            $"{horario.GetProperty("horaInicio").GetString()}-{horario.GetProperty("horaFin").GetString()} · " +
            $"{espacios} espacios";
        return (resumen, espacios);
    }
}
