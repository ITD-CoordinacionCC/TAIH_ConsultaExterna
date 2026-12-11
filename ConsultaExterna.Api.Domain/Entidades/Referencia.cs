using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>
/// Referencia de un paciente a otro servicio (CU-18), con el diagnóstico de la consulta que la
/// justifica, su folio de Consulta Externa y el folio que le dio el servicio destino. La API genera
/// la clave y el folio antes del envío, porque viajan al destino; por eso la clave se inserta con las
/// demás columnas.
/// </summary>
public sealed class Referencia : IEntidad
{
    public static string Tabla => "referencias";

    public static class Columnas
    {
        public static readonly Columna ConsultaId = new("consulta_id", DbType.Int64);
        public static readonly Columna DiagnosticoId = new("diagnostico_id", DbType.Int64);
        public static readonly Columna ServicioDestino = new("servicio_destino", DbType.String, Longitudes.ServicioDestino);
        public static readonly Columna Motivo = new("motivo", DbType.String, Longitudes.MotivoReferencia);
        public static readonly Columna Prioridad = new("prioridad", DbType.String, Longitudes.PrioridadReferencia);
        public static readonly Columna Folio = new("folio", DbType.String, Longitudes.Folio);
        public static readonly Columna FolioDestino = new("folio_destino", DbType.String, Longitudes.Folio);
        public static readonly Columna ReferidaEn = new("referida_en", DbType.DateTimeOffset);
    }

    public static List<Columna> ColumnasDatos =>
    [
        ColumnasComunes.Clave, Columnas.ConsultaId, Columnas.DiagnosticoId, Columnas.ServicioDestino, Columnas.Motivo,
        Columnas.Prioridad, Columnas.Folio, Columnas.FolioDestino, Columnas.ReferidaEn,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long ConsultaId { get; init; }

    public long DiagnosticoId { get; init; }

    /// <summary>Nombre de un <see cref="Enums.ServicioDestino"/>.</summary>
    public string ServicioDestino { get; init; } = string.Empty;

    public string Motivo { get; init; } = string.Empty;

    /// <summary>Nombre de una <see cref="Enums.PrioridadReferencia"/>.</summary>
    public string Prioridad { get; init; } = string.Empty;

    public string Folio { get; init; } = string.Empty;

    public string FolioDestino { get; init; } = string.Empty;

    public DateTimeOffset ReferidaEn { get; init; }
}
