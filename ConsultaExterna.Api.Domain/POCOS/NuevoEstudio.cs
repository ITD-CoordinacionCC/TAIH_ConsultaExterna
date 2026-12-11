using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Estudio de imagen que el médico solicita en la consulta (CU-14).</summary>
public sealed record NuevoEstudio(TipoEstudio TipoEstudio, string RegionAnatomica, string JustificacionClinica, PrioridadEstudio Prioridad);

/// <summary>Lo que la solicitud de estudio necesita de su consulta (CU-14): el paciente, el médico, su nombre y su cédula.</summary>
public sealed class ConsultaParaEstudio
{
    public Guid ClavePaciente { get; init; }

    public Guid ClaveMedico { get; init; }

    public string NombreMedico { get; init; } = string.Empty;

    public string CedulaMedico { get; init; } = string.Empty;
}

/// <summary>Solicitud que se envía a Imagenología (ENV-006): su clave, su consulta, el estudio y cuándo se solicitó, en UTC.</summary>
public sealed record EstudioImagenologia(Guid Clave, ConsultaParaEstudio Consulta, NuevoEstudio Estudio, DateTimeOffset SolicitadaEn);
