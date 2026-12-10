using System.Text.Json;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>Consulta de prueba en una línea: <c>Especialidad|fecha|Médico</c>; un campo vacío no se envía.</summary>
public sealed record ConsultaDisponibilidad(string Especialidad, string Fecha, string Medico)
{
    public static ConsultaDisponibilidad Desde(string texto)
    {
        var partes = texto.Split('|');
        return new ConsultaDisponibilidad(partes[0], partes[1], partes[2]);
    }

    /// <summary>
    /// La ruta de la API o de la página con el query string. Un nombre que no está en el catálogo
    /// viaja con una clave que no existe.
    /// </summary>
    public string Ruta(string ruta, Dictionary<string, Guid> especialidades, Dictionary<string, Guid> medicos)
    {
        var parametros = new List<(string Nombre, string Valor)>
        {
            ("claveEspecialidad", Clave(especialidades, Especialidad)),
            ("fecha", Fecha),
            ("claveMedico", Clave(medicos, Medico)),
        };
        return $"{ruta}?" + string.Join(
            "&", parametros.Where(parametro => parametro.Valor.Length > 0).Select(parametro => $"{parametro.Nombre}={parametro.Valor}"));
    }

    /// <summary>"hora médico consultorio" de cada espacio separados por "; ", o los errores de la respuesta.</summary>
    public static string Resumir(JsonDocument json) =>
        json.RootElement.TryGetProperty("errors", out var errores)
            ? string.Join(" ", errores.EnumerateArray().Select(error => error.GetString()))
            : string.Join("; ", json.RootElement.GetProperty("data").EnumerateArray()
                .Select(recurso => recurso.GetProperty("attributes"))
                .Select(espacio => $"{espacio.GetProperty("horaInicio").GetString()} " +
                    $"{espacio.GetProperty("medico").GetProperty("nombre").GetString()} " +
                    $"{espacio.GetProperty("consultorio").GetProperty("nombre").GetString()}"));

    private static string Clave(Dictionary<string, Guid> catalogo, string nombre) =>
        nombre.Length == 0 ? string.Empty : catalogo.GetValueOrDefault(nombre).ToString();
}
