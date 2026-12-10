using System.Globalization;
using ConsultaExterna.Api.Test.BaseDatos;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>Ubica la consulta de una prueba de los CU-10 en adelante: por la hora de su cita, la de otro médico o una que no existe.</summary>
public static class ClavesConsulta
{
    /// <summary>La consulta abierta de la médica de la agenda: es de otro médico.</summary>
    public const string DeOtroMedico = "otra";

    /// <summary>Una consulta que no existe.</summary>
    public const string Inexistente = "";

    /// <summary>La consulta de hoy del médico a esa hora (<c>HH:mm</c>), la de otro médico o una que no existe.</summary>
    public static Task<Guid> ClaveAsync(string cadena, string medico, string consulta) => consulta switch
    {
        Inexistente => Task.FromResult(Guid.NewGuid()),
        DeOtroMedico => ConsultasPrueba.ClaveConsultaAsync(cadena, UsuariosPrueba.MedicaAgendaDia, new TimeOnly(8, 30)),
        _ => ConsultasPrueba.ClaveConsultaAsync(cadena, medico, TimeOnly.Parse(consulta, CultureInfo.InvariantCulture)),
    };
}
