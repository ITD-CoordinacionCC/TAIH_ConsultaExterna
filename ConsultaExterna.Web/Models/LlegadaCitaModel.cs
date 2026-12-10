namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta de <c>POST api/interna/citas/{clave}/llegada</c>: la cita que quedó en espera.</summary>
public sealed class LlegadaCitaModel
{
    public Guid Clave { get; init; }
}
