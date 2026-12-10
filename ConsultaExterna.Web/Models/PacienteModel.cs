using System.Globalization;

namespace ConsultaExterna.Web.Models;

/// <summary>Paciente que regresa la API, con su vigencia de derechos.</summary>
public sealed record PacienteModel(
    Guid Clave,
    string Curp,
    string Nombre,
    DateOnly FechaNacimiento,
    string Sexo,
    bool Vigente,
    DateOnly? VigenteHasta)
{
    /// <summary>La API envía el sexo en MAYÚSCULAS (<c>HOMBRE</c>); la página lo muestra como "Hombre".</summary>
    public string SexoTexto => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Sexo.ToLowerInvariant());
}
