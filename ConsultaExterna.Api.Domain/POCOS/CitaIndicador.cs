namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Una cita del rango de los indicadores (CU-21), con su especialidad y los momentos que se promedian.</summary>
public sealed class CitaIndicador
{
    public Guid ClaveEspecialidad { get; init; }

    public string Especialidad { get; init; } = string.Empty;

    /// <summary>Estado de la cita, con su nombre (<c>Atendida</c>).</summary>
    public string Estado { get; init; } = string.Empty;

    public DateOnly Fecha { get; init; }

    public DateTimeOffset AgendadaEn { get; init; }

    public DateTimeOffset? LlegadaEn { get; init; }

    /// <summary>Inicio de su consulta; nulo si no se inició.</summary>
    public DateTimeOffset? InicioConsultaEn { get; init; }
}

/// <summary>Citas cuya fecha está entre <c>Desde</c> y <c>Hasta</c>, opcionalmente de una especialidad.</summary>
public sealed record FiltroIndicadores(DateOnly Desde, DateOnly Hasta, Guid? ClaveEspecialidad);
