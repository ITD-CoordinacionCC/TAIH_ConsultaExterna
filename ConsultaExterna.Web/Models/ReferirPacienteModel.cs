namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/consultas/{clave}/referencias</c>.</summary>
public sealed class ReferirPacienteModel
{
    /// <summary><c>QUIROFANO</c>, <c>PISO_HOSPITALARIO</c>, <c>URGENCIAS</c> o <c>TRABAJO_SOCIAL</c>.</summary>
    public string ServicioDestino { get; init; } = string.Empty;

    public string Motivo { get; init; } = string.Empty;

    public string CodigoCie10 { get; init; } = string.Empty;

    /// <summary><c>ORDINARIA</c>, <c>PREFERENTE</c> o <c>URGENTE</c>.</summary>
    public string Prioridad { get; init; } = string.Empty;

    /// <summary>Datos de la cirugía; solo van si el destino es Quirófano.</summary>
    public DatosCirugiaModel? Cirugia { get; init; }
}

/// <summary>Lo que Quirófano necesita para la solicitud de cirugía; sin sangre, el componente y las unidades van nulos.</summary>
public sealed class DatosCirugiaModel
{
    public string ClaveProcedimiento { get; init; } = string.Empty;

    /// <summary><c>ELECTIVA</c>, <c>URGENTE</c> o <c>EMERGENCIA</c>.</summary>
    public string TipoCirugia { get; init; } = string.Empty;

    public bool RequiereSangre { get; init; }

    /// <summary><c>ERITROCITOS</c>, <c>PLASMA_FRESCO_CONGELADO</c>, <c>PLAQUETAS</c> o <c>CRIOPRECIPITADO</c>.</summary>
    public string? ComponenteSangre { get; init; }

    public int? UnidadesSangre { get; init; }
}

/// <summary>Un procedimiento del catálogo de Quirófano, como lo regresa la API.</summary>
public sealed class ProcedimientoQuirurgicoModel
{
    public string ClaveProcedimiento { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;
}

/// <summary>Una referencia emitida (CU-18), como la regresa la API: su folio y el que le dio el servicio destino.</summary>
public sealed class ReferenciaModel
{
    public string Folio { get; init; } = string.Empty;

    public string ServicioDestino { get; init; } = string.Empty;

    public string FolioDestino { get; init; } = string.Empty;
}

/// <summary>Una referencia de la hoja de indicaciones, como la regresa la API.</summary>
public sealed class ReferenciaHojaModel
{
    public string ServicioDestino { get; init; } = string.Empty;

    public string Motivo { get; init; } = string.Empty;

    public string Prioridad { get; init; } = string.Empty;

    public string FolioDestino { get; init; } = string.Empty;
}
