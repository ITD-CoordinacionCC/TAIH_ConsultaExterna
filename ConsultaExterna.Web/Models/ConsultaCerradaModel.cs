namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta de <c>POST api/interna/consultas/{clave}/cierre</c>: la consulta cerrada y el folio de Expediente Clínico.</summary>
public sealed class ConsultaCerradaModel
{
    public Guid Clave { get; init; }

    public string FolioExpediente { get; init; } = string.Empty;
}
