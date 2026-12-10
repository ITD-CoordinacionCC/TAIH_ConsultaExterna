using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Nota de evolución de una consulta subsecuente (CU-11).</summary>
public sealed class NotaEvolucion : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna ConsultaId = new("consulta_id", DbType.Int64);
        public static readonly Columna Evolucion = new("evolucion", DbType.String, Longitudes.TextoClinico);
        public static readonly Columna RespuestaTratamiento = new("respuesta_tratamiento", DbType.String, Longitudes.RespuestaTratamiento);
        public static readonly Columna AjusteTratamiento = new("ajuste_tratamiento", DbType.String, Longitudes.TextoClinico);
        public static readonly Columna RegistradaEn = new("registrada_en", DbType.DateTimeOffset);
    }

    public static string Tabla => "notas_evolucion";

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.ConsultaId, Columnas.Evolucion, Columnas.RespuestaTratamiento, Columnas.AjusteTratamiento, Columnas.RegistradaEn,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long ConsultaId { get; init; }

    public string Evolucion { get; init; } = string.Empty;

    /// <summary>Nombre de un <see cref="Enums.RespuestaTratamiento"/>.</summary>
    public string RespuestaTratamiento { get; init; } = string.Empty;

    public string AjusteTratamiento { get; init; } = string.Empty;

    /// <summary>Momento del registro, en UTC.</summary>
    public DateTimeOffset RegistradaEn { get; init; }
}
