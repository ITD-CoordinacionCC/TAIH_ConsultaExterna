using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>
/// Solicitud de cita que manda otro módulo (REC-003), con su folio de Consulta Externa y el folio con
/// el que el módulo de origen la identifica. Recepción la agenda con el CU-04 y queda ligada a su cita.
/// </summary>
public sealed class SolicitudCita : IEntidad
{
    public static string Tabla => "solicitudes_cita";

    public static class Columnas
    {
        public static readonly Columna Folio = new("folio", DbType.String, Longitudes.Folio);
        public static readonly Columna ModuloOrigen = new("modulo_origen", DbType.String, Longitudes.ModuloOrigen);
        public static readonly Columna FolioReferencia = new("folio_referencia", DbType.String, Longitudes.Folio);
        public static readonly Columna ClavePaciente = new("clave_paciente", DbType.Guid);
        public static readonly Columna EspecialidadId = new("especialidad_id", DbType.Int64);
        public static readonly Columna FechaSugerida = new("fecha_sugerida", DbType.Date);
        public static readonly Columna Motivo = new("motivo", DbType.String, Longitudes.MotivoCita);
        public static readonly Columna RecibidaEn = new("recibida_en", DbType.DateTimeOffset);

        /// <summary>Cita que la atiende (CU-04); no se escribe al recibirla, así que no está en <see cref="ColumnasDatos"/>.</summary>
        public static readonly Columna CitaId = new("cita_id", DbType.Int64);
    }

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.Folio, Columnas.ModuloOrigen, Columnas.FolioReferencia, Columnas.ClavePaciente,
        Columnas.EspecialidadId, Columnas.FechaSugerida, Columnas.Motivo, Columnas.RecibidaEn,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public string Folio { get; init; } = string.Empty;

    public string ModuloOrigen { get; init; } = string.Empty;

    public string FolioReferencia { get; init; } = string.Empty;

    /// <summary>Clave del paciente en Trabajo Social, como en REC-001.</summary>
    public Guid ClavePaciente { get; init; }

    public long EspecialidadId { get; init; }

    public DateOnly FechaSugerida { get; init; }

    public string Motivo { get; init; } = string.Empty;

    /// <summary>Momento en que se recibió, en UTC.</summary>
    public DateTimeOffset RecibidaEn { get; init; }
}
