using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Referencia que el médico captura en la consulta (CU-18): destino, motivo, código CIE-10 del
/// diagnóstico que la justifica y prioridad; si va a Quirófano, además los datos de la cirugía.
/// </summary>
public sealed record NuevaReferencia(
    ServicioDestino ServicioDestino,
    string Motivo,
    string CodigoCie10,
    PrioridadReferencia Prioridad,
    DatosCirugia? Cirugia = null);

/// <summary>Datos de la cirugía para Quirófano (ENV-008); sin sangre, el componente y las unidades son nulos.</summary>
public sealed record DatosCirugia(
    string ClaveProcedimiento,
    TipoCirugia TipoCirugia,
    bool RequiereSangre,
    ComponenteSangre? ComponenteSangre,
    int? UnidadesSangre);

/// <summary>Lo que la referencia necesita de su consulta (CU-18): el paciente y el médico, con su clave pública, su nombre y su cédula.</summary>
public sealed class ConsultaParaReferencia
{
    public Guid ClavePaciente { get; init; }

    /// <summary>Clave pública del médico; viaja a Urgencias como <c>personalUuid</c> mientras no tenga uno propio.</summary>
    public Guid ClaveMedico { get; init; }

    public string NombreMedico { get; init; } = string.Empty;

    public string CedulaMedico { get; init; } = string.Empty;
}

/// <summary>Diagnóstico de la consulta que justifica la referencia.</summary>
public sealed class DiagnosticoReferencia
{
    public long Id { get; init; }

    public string CodigoCie10 { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;
}

/// <summary>
/// Referencia que se envía al servicio destino: su clave y su folio, su consulta, lo capturado, el
/// diagnóstico y cuándo se refirió, en UTC.
/// </summary>
public sealed record ReferenciaEnviada(
    Guid Clave,
    string Folio,
    ConsultaParaReferencia Consulta,
    NuevaReferencia Referencia,
    DiagnosticoReferencia Diagnostico,
    DateTimeOffset ReferidaEn);
