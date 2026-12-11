namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta de <c>GET api/interna/consultas/{clave}/hoja-indicaciones</c>: la hoja de una consulta cerrada.</summary>
public sealed class HojaIndicacionesModel
{
    public string NombrePaciente { get; init; } = string.Empty;

    public string NombreMedico { get; init; } = string.Empty;

    public string Especialidad { get; init; } = string.Empty;

    /// <summary>Inicio de la consulta, con su desfase (UTC).</summary>
    public DateTimeOffset InicioEn { get; init; }

    public List<DiagnosticoHistorialModel> Diagnosticos { get; init; } = [];

    public string PlanManejo { get; init; } = string.Empty;

    public DateOnly? FechaSeguimiento { get; init; }

    /// <summary>La receta de la consulta; nula si no tiene.</summary>
    public RecetaModel? Receta { get; init; }

    public List<EstudioSolicitadoModel> EstudiosSolicitados { get; init; } = [];

    public List<ReferenciaHojaModel> Referencias { get; init; } = [];
}
