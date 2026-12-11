using System.Globalization;
using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>Cómo se muestra un estudio solicitado (CU-14) en la hoja, el historial y su resultado (CU-15).</summary>
public static class TextoEstudio
{
    /// <summary><c>{0}</c> es el tipo y <c>{1}</c> la región.</summary>
    public const string Corto = "{0} de {1}";

    /// <summary><c>{0}</c> es el estudio corto, <c>{1}</c> la prioridad y <c>{2}</c> el folio de Imagenología.</summary>
    public const string Completo = "{0} ({1}), folio {2}";

    /// <summary>Estados de Imagenología y su texto.</summary>
    public static readonly Dictionary<string, string> Estados = new()
    {
        ["SOLICITADA"] = "Solicitado",
        ["PROGRAMADA"] = "Programado",
        ["REALIZADA"] = "Realizado",
        ["INTERPRETADA"] = "Interpretado",
        ["CANCELADA"] = "Cancelado",
        ["EN_SALA"] = "En sala",
        ["RECHAZADA"] = "Rechazado por Imagenología",
    };

    /// <summary>"Radiografía de Tórax".</summary>
    public static string DeCorto(string tipo, string region) =>
        string.Format(CultureInfo.InvariantCulture, Corto, EntradaEstudio.Tipos[tipo], region);

    /// <summary>"Radiografía de Tórax (preferente), folio IMG-SOL-000078".</summary>
    public static string De(string tipo, string region, string prioridad, string folio) =>
        string.Format(CultureInfo.InvariantCulture, Completo, DeCorto(tipo, region), EntradaEstudio.Prioridades[prioridad].ToLowerInvariant(), folio);

    public static string De(EstudioSolicitadoModel estudio) =>
        De(estudio.TipoEstudio, estudio.RegionAnatomica, estudio.Prioridad, estudio.FolioImagenologia);
}
