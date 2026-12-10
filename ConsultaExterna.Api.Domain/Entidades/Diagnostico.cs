using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Diagnóstico de una consulta, con su código CIE-10 (CU-10).</summary>
public sealed class Diagnostico : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna ConsultaId = new("consulta_id", DbType.Int64);
        public static readonly Columna Cie10Id = new("cie10_id", DbType.Int64);
        public static readonly Columna Tipo = new("tipo", DbType.String, Longitudes.TipoDiagnostico);
        public static readonly Columna Certeza = new("certeza", DbType.String, Longitudes.CertezaDiagnostico);
        public static readonly Columna Observaciones = new("observaciones", DbType.String, Longitudes.ObservacionesDiagnostico);
        public static readonly Columna RegistradoEn = new("registrado_en", DbType.DateTimeOffset);
    }

    public static string Tabla => "diagnosticos";

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.ConsultaId, Columnas.Cie10Id, Columnas.Tipo, Columnas.Certeza, Columnas.Observaciones, Columnas.RegistradoEn,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long ConsultaId { get; init; }

    public long Cie10Id { get; init; }

    /// <summary>Nombre de un <see cref="Enums.TipoDiagnostico"/>.</summary>
    public string Tipo { get; init; } = string.Empty;

    /// <summary>Nombre de un <see cref="Enums.CertezaDiagnostico"/>.</summary>
    public string Certeza { get; init; } = string.Empty;

    /// <summary>Nulas si el médico no escribió ninguna.</summary>
    public string? Observaciones { get; init; }

    /// <summary>Momento del registro, en UTC.</summary>
    public DateTimeOffset RegistradoEn { get; init; }
}
