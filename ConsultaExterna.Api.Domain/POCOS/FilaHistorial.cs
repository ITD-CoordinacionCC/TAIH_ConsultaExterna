using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Una consulta del historial con uno de sus diagnósticos (CU-13): una fila por diagnóstico, o una
/// sola con los datos del diagnóstico nulos si la consulta no tiene ninguno.
/// </summary>
public sealed class FilaHistorial : ConRecetaLeida
{
    public Guid Clave { get; init; }

    public DateTimeOffset InicioEn { get; init; }

    public string NombreMedico { get; init; } = string.Empty;

    public EstadoConsulta Estado { get; init; }

    public string? CodigoCie10 { get; init; }

    public string? DescripcionCie10 { get; init; }

    public TipoDiagnostico? TipoDiagnostico { get; init; }
}

/// <summary>Una página del historial: las filas de sus consultas y los estudios solicitados en ellas.</summary>
public sealed record HistorialLeido(List<FilaHistorial> Filas, List<EstudioDeConsulta> Estudios);
