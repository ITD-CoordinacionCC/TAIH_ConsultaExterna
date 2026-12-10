using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Options;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>Convierte la hora del <see cref="TimeProvider"/> a la zona horaria del hospital.</summary>
public sealed class RelojHospital(TimeProvider reloj, IOptions<OpcionesHospital> opciones) : IRelojHospital
{
    private readonly TimeZoneInfo zona = TimeZoneInfo.FindSystemTimeZoneById(opciones.Value.ZonaHoraria);

    public DateTime AhoraLocal() => ALocal(reloj.GetUtcNow());

    public DateTime ALocal(DateTimeOffset momento) => TimeZoneInfo.ConvertTime(momento, zona).DateTime;

    public DateTimeOffset AhoraUtc() => reloj.GetUtcNow();
}
