using Microsoft.Extensions.Options;

namespace ConsultaExterna.Web.Services;

/// <summary>Fecha de hoy y horas en el reloj local del hospital, a partir del <see cref="TimeProvider"/>.</summary>
public sealed class RelojHospital(TimeProvider reloj, IOptions<OpcionesHospital> opciones)
{
    private readonly TimeZoneInfo zona = TimeZoneInfo.FindSystemTimeZoneById(opciones.Value.ZonaHoraria);

    public DateOnly Hoy() => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(reloj.GetUtcNow(), zona).DateTime);

    /// <summary>La hora local del hospital que corresponde a una hora en UTC.</summary>
    public DateTime ALocal(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zona);
}
