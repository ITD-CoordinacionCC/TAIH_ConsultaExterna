namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta de <c>POST api/interna/consultas/{clave}/nota-evolucion</c>: la nota registrada.</summary>
public sealed class NotaEvolucionRegistradaModel
{
    public Guid Clave { get; init; }
}
