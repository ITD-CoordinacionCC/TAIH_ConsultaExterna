using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Orientación, vacunación o detección hecha en una consulta (CU-12).</summary>
public sealed class AccionPreventiva : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna ConsultaId = new("consulta_id", DbType.Int64);
        public static readonly Columna Tipo = new("tipo", DbType.String, Longitudes.TipoAccionPreventiva);
        public static readonly Columna Descripcion = new("descripcion", DbType.String, Longitudes.DescripcionAccionPreventiva);
        public static readonly Columna Resultado = new("resultado", DbType.String, Longitudes.ResultadoAccionPreventiva);
        public static readonly Columna RegistradaEn = new("registrada_en", DbType.DateTimeOffset);
    }

    public static string Tabla => "acciones_preventivas";

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.ConsultaId, Columnas.Tipo, Columnas.Descripcion, Columnas.Resultado, Columnas.RegistradaEn,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long ConsultaId { get; init; }

    /// <summary>Nombre de un <see cref="Enums.TipoAccionPreventiva"/>.</summary>
    public string Tipo { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;

    /// <summary>Solo en la detección; nulo en la orientación y la vacunación.</summary>
    public string? Resultado { get; init; }

    /// <summary>Momento del registro, en UTC.</summary>
    public DateTimeOffset RegistradaEn { get; init; }
}
