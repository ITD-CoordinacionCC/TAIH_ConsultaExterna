using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Medicamento de una receta, con su dosis, vía, frecuencia, duración y cantidad (CU-17).</summary>
public sealed class PartidaReceta : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna RecetaId = new("receta_id", DbType.Int64);
        public static readonly Columna ClaveMedicamento = new("clave_medicamento", DbType.String, Longitudes.ClaveMedicamento);
        public static readonly Columna Dosis = new("dosis", DbType.String, Longitudes.Dosis);
        public static readonly Columna ViaAdministracion = new("via_administracion", DbType.String, Longitudes.ViaAdministracion);
        public static readonly Columna FrecuenciaHoras = new("frecuencia_horas", DbType.Int16);
        public static readonly Columna DuracionDias = new("duracion_dias", DbType.Int16);
        public static readonly Columna Cantidad = new("cantidad", DbType.Int16);
    }

    public static string Tabla => "partidas_receta";

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.RecetaId, Columnas.ClaveMedicamento, Columnas.Dosis, Columnas.ViaAdministracion,
        Columnas.FrecuenciaHoras, Columnas.DuracionDias, Columnas.Cantidad,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long RecetaId { get; init; }

    /// <summary>Clave del medicamento en el cuadro básico de Farmacia.</summary>
    public string ClaveMedicamento { get; init; } = string.Empty;

    public string Dosis { get; init; } = string.Empty;

    /// <summary>Nombre de una <see cref="Enums.ViaAdministracion"/>.</summary>
    public string ViaAdministracion { get; init; } = string.Empty;

    public short FrecuenciaHoras { get; init; }

    public short DuracionDias { get; init; }

    public short Cantidad { get; init; }
}
