using System.Globalization;
using System.Text.Json;
using ConsultaExterna.Api.Test.BaseDatos;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Cita de prueba. El espacio se escribe <c>Médico|fecha|hora</c> y se busca en la base;
/// <c>inexistente</c> viaja con una clave que no existe y un texto vacío no se envía. Un motivo
/// <c>#N</c> son N letras.
/// </summary>
public sealed record SolicitudCita(string ClavePaciente, string Espacio, string Motivo)
{
    public const string EspacioInexistente = "inexistente";

    /// <summary>Clave del espacio en la base de pruebas, o nula si no se envía.</summary>
    public async Task<Guid?> ClaveEspacioAsync(string cadena)
    {
        if (Espacio.Length == 0)
        {
            return null;
        }

        var partes = Espacio.Split('|');
        return Espacio == EspacioInexistente
            ? Guid.Parse("019b0a3c-0000-7000-8000-000000000000")
            : await ConsultasPrueba.ClaveEspacioAsync(
                cadena,
                partes[0],
                DateOnly.Parse(partes[1], CultureInfo.InvariantCulture),
                TimeOnly.Parse(partes[2], CultureInfo.InvariantCulture));
    }

    public string MotivoCompleto =>
        Motivo.StartsWith('#') ? new string('x', int.Parse(Motivo[1..], CultureInfo.InvariantCulture)) : Motivo;

    public object Cuerpo(Guid? claveEspacio) => new
    {
        clavePaciente = ClavePaciente.Length == 0 ? (Guid?)null : Guid.Parse(ClavePaciente),
        claveEspacio,
        motivo = MotivoCompleto,
    };

    /// <summary>"fecha inicio-fin médico consultorio" de la cita agendada, o los errores de la respuesta.</summary>
    public static string Resumir(JsonDocument json)
    {
        if (json.RootElement.TryGetProperty("errors", out var errores))
        {
            return string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()));
        }

        var cita = ApiCliente.Atributos(json);
        return $"{cita.GetProperty("fecha").GetString()} " +
            $"{cita.GetProperty("horaInicio").GetString()}-{cita.GetProperty("horaFin").GetString()} " +
            $"{cita.GetProperty("medico").GetProperty("nombre").GetString()} " +
            $"{cita.GetProperty("consultorio").GetProperty("nombre").GetString()}";
    }
}
