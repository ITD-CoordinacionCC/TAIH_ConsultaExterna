namespace ConsultaExterna.Web.Models;

/// <summary>Respuesta de <c>POST api/interna/citas/{clave}/cancelacion</c>: la cita que quedó cancelada.</summary>
public sealed class CitaCanceladaModel
{
    public Guid Clave { get; init; }
}
