namespace ConsultaExterna.Api.Domain.Constantes;

/// <summary>
/// Folio de la nota de una consulta en Expediente Clínico (<c>folioReferencia</c> de ENV-003): el
/// código del módulo, el año local del inicio y un número de seis dígitos, como <c>CE-NOTA-2026-000001</c>.
/// </summary>
public static class FoliosNota
{
    public const string Tipo = "NOTA";

    /// <summary>Tipo del folio de la receta (CU-17), como <c>CE-REC-2026-000001</c>.</summary>
    public const string TipoReceta = "REC";

    public static string Crear(int anio, long numero) =>
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{ModuloHospital.Codigo}-{Tipo}-{anio}-{numero:D6}");

    /// <summary>
    /// Folio de la receta de la consulta: el de su nota con el tipo de receta. Como una consulta tiene
    /// a lo más una receta, el folio no cambia si su envío a Farmacia se reintenta.
    /// </summary>
    public static string Receta(string folioNota) =>
        $"{ModuloHospital.Codigo}-{TipoReceta}-{folioNota[$"{ModuloHospital.Codigo}-{Tipo}-".Length..]}";
}
