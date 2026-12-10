using System.Data;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Bloque en que un médico atiende en un consultorio en una fecha, en el reloj local del hospital.</summary>
public sealed class HorarioAtencion : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna MedicoId = new("medico_id", DbType.Int64);
        public static readonly Columna ConsultorioId = new("consultorio_id", DbType.Int64);
        public static readonly Columna Fecha = new("fecha", DbType.Date);
        public static readonly Columna HoraInicio = new("hora_inicio", DbType.Time);
        public static readonly Columna HoraFin = new("hora_fin", DbType.Time);
        public static readonly Columna DuracionMinutos = new("duracion_minutos", DbType.Int32);
    }

    public static string Tabla => "horarios_atencion";

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.MedicoId, Columnas.ConsultorioId, Columnas.Fecha,
        Columnas.HoraInicio, Columnas.HoraFin, Columnas.DuracionMinutos,
    ];

    public long MedicoId { get; init; }

    public long ConsultorioId { get; init; }

    public DateOnly Fecha { get; init; }

    public TimeOnly HoraInicio { get; init; }

    public TimeOnly HoraFin { get; init; }

    public int DuracionMinutos { get; init; }
}
