using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Reserva de un espacio para un paciente de Trabajo Social.</summary>
public sealed class Cita : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna EspacioId = new("espacio_id", DbType.Int64);
        public static readonly Columna ClavePaciente = new("clave_paciente", DbType.Guid);
        public static readonly Columna NombrePaciente = new("nombre_paciente", DbType.String, Longitudes.NombreCompleto);
        public static readonly Columna Motivo = new("motivo", DbType.String, Longitudes.MotivoCita);
        public static readonly Columna Estado = new("estado", DbType.String, Longitudes.EstadoCita);
        public static readonly Columna AgendadaEn = new("agendada_en", DbType.DateTimeOffset);

        /// <summary>Hora de llegada (CU-07); no se escribe al agendar, así que no está en <see cref="ColumnasDatos"/>.</summary>
        public static readonly Columna LlegadaEn = new("llegada_en", DbType.DateTimeOffset);

        /// <summary>Motivo y momento de la cancelación (CU-06); tampoco se escriben al agendar.</summary>
        public static readonly Columna MotivoCancelacion = new("motivo_cancelacion", DbType.String, Longitudes.MotivoCancelacion);

        public static readonly Columna CanceladaEn = new("cancelada_en", DbType.DateTimeOffset);
    }

    public static string Tabla => "citas";

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.EspacioId, Columnas.ClavePaciente, Columnas.NombrePaciente,
        Columnas.Motivo, Columnas.Estado, Columnas.AgendadaEn,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long EspacioId { get; init; }

    public Guid ClavePaciente { get; init; }

    public string NombrePaciente { get; init; } = string.Empty;

    public string Motivo { get; init; } = string.Empty;

    /// <summary>Nombre de un <see cref="Enums.EstadoCita"/>.</summary>
    public string Estado { get; init; } = string.Empty;

    /// <summary>Momento en que se agendó, en UTC.</summary>
    public DateTimeOffset AgendadaEn { get; init; }
}
