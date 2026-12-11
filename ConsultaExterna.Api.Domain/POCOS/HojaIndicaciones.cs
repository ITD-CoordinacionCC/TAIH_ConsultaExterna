using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Lo que se lee de una consulta para su hoja de indicaciones (CU-20): su estado, su paciente, su
/// médico, su cierre, su receta y sus diagnósticos, el principal primero.
/// </summary>
public sealed class HojaIndicaciones : ConRecetaLeida
{
    public EstadoConsulta Estado { get; init; }

    public string NombrePaciente { get; init; } = string.Empty;

    public string NombreMedico { get; init; } = string.Empty;

    public string Especialidad { get; init; } = string.Empty;

    public DateTimeOffset InicioEn { get; init; }

    /// <summary>Nulo mientras la consulta está abierta.</summary>
    public string? PlanManejo { get; init; }

    public DateOnly? FechaSeguimiento { get; init; }

    public List<DiagnosticoHoja> Diagnosticos { get; set; } = [];

    /// <summary>Los estudios solicitados en la consulta (CU-14), en el orden en que se solicitaron.</summary>
    public List<EstudioHoja> Estudios { get; set; } = [];
}

/// <summary>Estudio de la hoja de indicaciones, con su clave para consultar su resultado.</summary>
public sealed class EstudioHoja
{
    public Guid Clave { get; init; }

    public TipoEstudio TipoEstudio { get; init; }

    public string RegionAnatomica { get; init; } = string.Empty;

    public PrioridadEstudio Prioridad { get; init; }

    public string FolioImagenologia { get; init; } = string.Empty;
}

/// <summary>Diagnóstico de la hoja de indicaciones.</summary>
public sealed class DiagnosticoHoja
{
    public string CodigoCie10 { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;

    public TipoDiagnostico Tipo { get; init; }
}
