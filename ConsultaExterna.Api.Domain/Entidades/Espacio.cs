using System.Data;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Intervalo de un horario de atención que puede ocuparse con una cita.</summary>
public sealed class Espacio : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna HorarioId = new("horario_id", DbType.Int64);
        public static readonly Columna HoraInicio = new("hora_inicio", DbType.Time);
        public static readonly Columna HoraFin = new("hora_fin", DbType.Time);
        public static readonly Columna Ocupado = new("ocupado", DbType.Boolean);
    }

    public static string Tabla => "espacios";

    public static List<Columna> ColumnasDatos => [Columnas.HorarioId, Columnas.HoraInicio, Columnas.HoraFin, Columnas.Ocupado];

    public long HorarioId { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public bool Ocupado { get; init; }
}
