using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>
/// Estudio de imagen solicitado en una consulta (CU-14), con el folio que le dio Imagenología. La API
/// genera la clave antes del envío, porque viaja a Imagenología para que un reintento no duplique la
/// solicitud; por eso la clave se inserta con las demás columnas.
/// </summary>
public sealed class SolicitudEstudio : IEntidad
{
    public static string Tabla => "solicitudes_estudio";

    public static class Columnas
    {
        public static readonly Columna ConsultaId = new("consulta_id", DbType.Int64);
        public static readonly Columna TipoEstudio = new("tipo_estudio", DbType.String, Longitudes.TipoEstudio);
        public static readonly Columna RegionAnatomica = new("region_anatomica", DbType.String, Longitudes.RegionAnatomica);
        public static readonly Columna JustificacionClinica = new("justificacion_clinica", DbType.String, Longitudes.JustificacionClinica);
        public static readonly Columna Prioridad = new("prioridad", DbType.String, Longitudes.PrioridadEstudio);
        public static readonly Columna FolioImagenologia = new("folio_imagenologia", DbType.String, Longitudes.Folio);
        public static readonly Columna SolicitadaEn = new("solicitada_en", DbType.DateTimeOffset);
    }

    public static List<Columna> ColumnasDatos =>
    [
        ColumnasComunes.Clave, Columnas.ConsultaId, Columnas.TipoEstudio, Columnas.RegionAnatomica, Columnas.JustificacionClinica,
        Columnas.Prioridad, Columnas.FolioImagenologia, Columnas.SolicitadaEn,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long ConsultaId { get; init; }

    /// <summary>Nombre de un <see cref="Enums.TipoEstudio"/>.</summary>
    public string TipoEstudio { get; init; } = string.Empty;

    public string RegionAnatomica { get; init; } = string.Empty;

    public string JustificacionClinica { get; init; } = string.Empty;

    /// <summary>Nombre de una <see cref="Enums.PrioridadEstudio"/>.</summary>
    public string Prioridad { get; init; } = string.Empty;

    public string FolioImagenologia { get; init; } = string.Empty;

    public DateTimeOffset SolicitadaEn { get; init; }
}
