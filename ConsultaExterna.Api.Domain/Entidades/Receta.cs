using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Receta de una consulta, con el folio y el estado que le dio Farmacia (CU-17).</summary>
public sealed class Receta : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna ConsultaId = new("consulta_id", DbType.Int64);
        public static readonly Columna Folio = new("folio", DbType.String, Longitudes.Folio);
        public static readonly Columna FolioFarmacia = new("folio_farmacia", DbType.String, Longitudes.Folio);
        public static readonly Columna Estado = new("estado", DbType.String, Longitudes.EstadoReceta);
        public static readonly Columna EmitidaEn = new("emitida_en", DbType.DateTimeOffset);
    }

    public static string Tabla => "recetas";

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.ConsultaId, Columnas.Folio, Columnas.FolioFarmacia, Columnas.Estado, Columnas.EmitidaEn,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long ConsultaId { get; init; }

    /// <summary>Folio de Consulta Externa (<see cref="FoliosNota.Receta"/>).</summary>
    public string Folio { get; init; } = string.Empty;

    /// <summary>Folio con el que el paciente recoge la receta en Farmacia.</summary>
    public string FolioFarmacia { get; init; } = string.Empty;

    /// <summary>Nombre de un <see cref="Enums.EstadoReceta"/>.</summary>
    public string Estado { get; init; } = string.Empty;

    /// <summary>Momento de la emisión, en UTC.</summary>
    public DateTimeOffset EmitidaEn { get; init; }
}
