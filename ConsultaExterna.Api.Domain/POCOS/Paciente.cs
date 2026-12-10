using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Paciente como lo entrega Trabajo Social (ENV-001), con su vigencia de derechos.</summary>
public sealed record Paciente(
    Guid Clave,
    string Curp,
    string Nombre,
    string PrimerApellido,
    string? SegundoApellido,
    DateOnly FechaNacimiento,
    Sexo Sexo,
    VigenciaDerechos VigenciaDerechos)
{
    /// <summary>Nombre y apellidos; el segundo apellido es opcional.</summary>
    public string NombreCompleto =>
        string.Join(' ', new List<string?> { Nombre, PrimerApellido, SegundoApellido }.Where(parte => !string.IsNullOrWhiteSpace(parte)));
}

/// <summary>Si el paciente tiene derecho al servicio y hasta cuándo.</summary>
public sealed record VigenciaDerechos(bool Vigente, DateOnly? VigenteHasta);
