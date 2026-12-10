using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>Consulta de una cita: la valoración inicial y los signos vitales (CU-09).</summary>
public sealed class Consulta : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna CitaId = new("cita_id", DbType.Int64);
        public static readonly Columna Tipo = new("tipo", DbType.String, Longitudes.TipoConsulta);
        public static readonly Columna MotivoConsulta = new("motivo_consulta", DbType.String, Longitudes.MotivoConsulta);
        public static readonly Columna PadecimientoActual = new("padecimiento_actual", DbType.String, Longitudes.TextoClinico);
        public static readonly Columna TensionArterialSistolica = new("tension_arterial_sistolica", DbType.Int16);
        public static readonly Columna TensionArterialDiastolica = new("tension_arterial_diastolica", DbType.Int16);
        public static readonly Columna FrecuenciaCardiaca = new("frecuencia_cardiaca", DbType.Int16);
        public static readonly Columna FrecuenciaRespiratoria = new("frecuencia_respiratoria", DbType.Int16);
        public static readonly Columna Temperatura = new("temperatura", DbType.Decimal);
        public static readonly Columna SaturacionOxigeno = new("saturacion_oxigeno", DbType.Int16);
        public static readonly Columna PesoKg = new("peso_kg", DbType.Decimal);
        public static readonly Columna TallaCm = new("talla_cm", DbType.Int16);
        public static readonly Columna ExploracionFisica = new("exploracion_fisica", DbType.String, Longitudes.TextoClinico);
        public static readonly Columna Estado = new("estado", DbType.String, Longitudes.EstadoConsulta);
        public static readonly Columna InicioEn = new("inicio_en", DbType.DateTimeOffset);
        public static readonly Columna FolioNota = new("folio_nota", DbType.String, Longitudes.Folio);

        /// <summary>Datos del cierre (CU-19); no se escriben al iniciar, así que no están en <see cref="ColumnasDatos"/>.</summary>
        public static readonly Columna PlanManejo = new("plan_manejo", DbType.String, Longitudes.TextoClinico);

        public static readonly Columna FechaSeguimiento = new("fecha_seguimiento", DbType.Date);
        public static readonly Columna FolioExpediente = new("folio_expediente", DbType.String, Longitudes.Folio);
        public static readonly Columna CerradaEn = new("cerrada_en", DbType.DateTimeOffset);
    }

    public static string Tabla => "consultas";

    public static List<Columna> ColumnasDatos =>
    [
        Columnas.CitaId, Columnas.Tipo, Columnas.MotivoConsulta, Columnas.PadecimientoActual,
        Columnas.TensionArterialSistolica, Columnas.TensionArterialDiastolica, Columnas.FrecuenciaCardiaca,
        Columnas.FrecuenciaRespiratoria, Columnas.Temperatura, Columnas.SaturacionOxigeno, Columnas.PesoKg,
        Columnas.TallaCm, Columnas.ExploracionFisica, Columnas.Estado, Columnas.InicioEn, Columnas.FolioNota,
    ];

    public long Id { get; init; }

    public Guid Clave { get; init; }

    public long CitaId { get; init; }

    /// <summary>Nombre de un <see cref="Enums.TipoConsulta"/>.</summary>
    public string Tipo { get; init; } = string.Empty;

    public string MotivoConsulta { get; init; } = string.Empty;

    public string PadecimientoActual { get; init; } = string.Empty;

    public short TensionArterialSistolica { get; init; }

    public short TensionArterialDiastolica { get; init; }

    public short FrecuenciaCardiaca { get; init; }

    public short FrecuenciaRespiratoria { get; init; }

    public decimal Temperatura { get; init; }

    public short SaturacionOxigeno { get; init; }

    public decimal PesoKg { get; init; }

    public short TallaCm { get; init; }

    public string ExploracionFisica { get; init; } = string.Empty;

    /// <summary>Nombre de un <see cref="Enums.EstadoConsulta"/>.</summary>
    public string Estado { get; init; } = string.Empty;

    /// <summary>Hora de inicio, en UTC.</summary>
    public DateTimeOffset InicioEn { get; init; }

    /// <summary>Folio de la nota que se envía a Expediente Clínico al cerrar (<see cref="Constantes.FoliosNota"/>).</summary>
    public string FolioNota { get; init; } = string.Empty;
}
