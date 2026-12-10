namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/consultas/{clave}/nota-evolucion</c>.</summary>
public sealed class RegistrarNotaEvolucionModel
{
    public string Evolucion { get; init; } = string.Empty;

    /// <summary><c>MEJORIA</c>, <c>SIN_CAMBIOS</c> o <c>EMPEORAMIENTO</c>.</summary>
    public string RespuestaTratamiento { get; init; } = string.Empty;

    public string AjusteTratamiento { get; init; } = string.Empty;
}
