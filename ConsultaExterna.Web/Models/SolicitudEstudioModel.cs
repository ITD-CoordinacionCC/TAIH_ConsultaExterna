namespace ConsultaExterna.Web.Models;

/// <summary>Un estudio solicitado (CU-14), como lo regresa la API: su clave y el folio que le dio Imagenología.</summary>
public sealed class SolicitudEstudioModel
{
    public Guid Clave { get; init; }

    public string FolioImagenologia { get; init; } = string.Empty;
}
