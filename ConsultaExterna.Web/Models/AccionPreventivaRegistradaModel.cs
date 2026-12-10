namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta de <c>POST api/interna/consultas/{clave}/acciones-preventivas</c>: la acción registrada.</summary>
public sealed class AccionPreventivaRegistradaModel
{
    public Guid Clave { get; init; }
}
