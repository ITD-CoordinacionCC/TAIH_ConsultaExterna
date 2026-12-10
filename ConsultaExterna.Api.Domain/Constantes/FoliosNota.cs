namespace ConsultaExterna.Api.Domain.Constantes;

/// <summary>
/// Folio de la nota de una consulta en Expediente Clínico (<c>folioReferencia</c> de ENV-003): el
/// código del módulo, el año local del inicio y un número de seis dígitos, como <c>CE-NOTA-2026-000001</c>.
/// </summary>
public static class FoliosNota
{
    public const string Tipo = "NOTA";

    public static string Crear(int anio, long numero) =>
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{ModuloHospital.Codigo}-{Tipo}-{anio}-{numero:D6}");
}
