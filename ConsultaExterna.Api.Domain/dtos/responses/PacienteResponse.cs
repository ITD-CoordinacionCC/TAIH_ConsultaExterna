using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Paciente encontrado en Trabajo Social y si tiene derecho al servicio.</summary>
public sealed record PacienteResponse(
    Guid Clave,
    string Curp,
    string Nombre,
    DateOnly FechaNacimiento,
    Sexo Sexo,
    bool Vigente,
    DateOnly? VigenteHasta);
