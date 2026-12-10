namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta de <c>POST api/interna/consultas</c>: la consulta que quedó abierta.</summary>
public sealed class ConsultaIniciadaModel
{
    public Guid Clave { get; init; }
}
