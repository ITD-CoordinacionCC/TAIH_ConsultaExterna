namespace ConsultaExterna.Web.Models;

/// <summary>Consulta del historial del paciente, como la regresa <c>GET api/interna/pacientes/{clave}/consultas</c>.</summary>
public sealed class ConsultaHistorialModel
{
    public Guid Clave { get; init; }

    /// <summary>Inicio de la consulta, con su desfase (UTC).</summary>
    public DateTimeOffset InicioEn { get; init; }

    public string NombreMedico { get; init; } = string.Empty;

    /// <summary><c>ABIERTA</c> o <c>CERRADA</c>.</summary>
    public string Estado { get; init; } = string.Empty;

    public List<DiagnosticoHistorialModel> Diagnosticos { get; init; } = [];

    /// <summary>La receta de la consulta; nula si no tiene.</summary>
    public RecetaModel? Receta { get; init; }

    public List<EstudioSolicitadoModel> EstudiosSolicitados { get; init; } = [];
}

/// <summary>Diagnóstico de una consulta del historial.</summary>
public sealed class DiagnosticoHistorialModel
{
    public string CodigoCie10 { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;

    /// <summary><c>PRINCIPAL</c> o <c>SECUNDARIO</c>.</summary>
    public string Tipo { get; init; } = string.Empty;
}
