namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/consultas/{clave}/cierre</c>.</summary>
public sealed class CerrarConsultaModel
{
    public string PlanManejo { get; init; } = string.Empty;

    public DateOnly? FechaSeguimiento { get; init; }
}
