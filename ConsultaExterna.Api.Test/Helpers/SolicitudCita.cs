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
    public Task<Guid?> ClaveEspacioAsync(string cadena) => ClaveEspacioAsync(cadena, Espacio);

    /// <summary>Clave del espacio <c>Médico|fecha|hora</c>; <c>inexistente</c> da una que no existe y un texto vacío, nula.</summary>
    public static async Task<Guid?> ClaveEspacioAsync(string cadena, string espacio)
    {
        if (espacio.Length == 0)
        {
            return null;
        }

        var partes = espacio.Split('|');
        return espacio == EspacioInexistente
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

    /// <summary>"fecha inicio-fin médico consultorio" de la cita, o los errores de la respuesta.</summary>
    public static string Resumir(JsonDocument json) =>
        json.RootElement.TryGetProperty("errors", out var errores)
            ? string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()))
            : Resumir(ApiCliente.Atributos(json));

    /// <summary>Cada cita de la lista resumida como en <see cref="Resumir(JsonDocument)"/>, separadas por "; ", o los errores.</summary>
    public static string ResumirLista(JsonDocument json) =>
        json.RootElement.TryGetProperty("errors", out _)
            ? Resumir(json)
            : string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray()
                .Select(recurso => Resumir(recurso.GetProperty("attributes"))));

    private static string Resumir(JsonElement cita) =>
        $"{cita.GetProperty("fecha").GetString()} " +
        $"{cita.GetProperty("horaInicio").GetString()}-{cita.GetProperty("horaFin").GetString()} " +
        $"{cita.GetProperty("medico").GetProperty("nombre").GetString()} " +
        $"{cita.GetProperty("consultorio").GetProperty("nombre").GetString()}";
}
