using System.Globalization;

namespace ConsultaExterna.Web.Test.Helpers;

/// <summary>
/// Búsqueda y cita del CU-04 desde la página. La especialidad se elige por su nombre en la lista de
/// la página y el espacio llega por su clave. Un motivo <c>#N</c> son N letras.
/// </summary>
public sealed record SolicitudAgenda(string Curp, string Especialidad, DateOnly Fecha, string Motivo)
{
    public string MotivoCompleto =>
        Motivo.StartsWith('#') ? new string('x', int.Parse(Motivo[1..], CultureInfo.InvariantCulture)) : Motivo;

    /// <summary>Los campos de la búsqueda, como los envía el formulario.</summary>
    public Dictionary<string, string> Filtro(Dictionary<string, string> especialidades) => new()
    {
        ["Filtro.Curp"] = Curp,
        ["Filtro.ClaveEspecialidad"] = especialidades[Especialidad],
        ["Filtro.Fecha"] = Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
    };
}
