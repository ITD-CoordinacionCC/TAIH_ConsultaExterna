namespace ConsultaExterna.Web.Models;

/// <summary>Indicadores de una especialidad, como los regresa <c>GET api/interna/indicadores-oportunidad</c>.</summary>
public sealed class IndicadoresEspecialidadModel
{
    public string Especialidad { get; init; } = string.Empty;

    /// <summary>Minutos de la llegada al inicio de la consulta; nulo si ninguna consulta se inició.</summary>
    public decimal? EsperaPromedioMinutos { get; init; }

    /// <summary>Días entre que se agenda la cita y su fecha; nulo si no hay citas.</summary>
    public decimal? DiasPromedioAgenda { get; init; }

    public int CitasAtendidas { get; init; }

    public int CitasCanceladas { get; init; }
}
