namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/citas</c>.</summary>
public sealed class AgendarCitaModel
{
    public Guid ClavePaciente { get; init; }

    public Guid ClaveEspacio { get; init; }

    public string Motivo { get; init; } = string.Empty;
}
