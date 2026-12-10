namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/consultas/{clave}/receta</c>.</summary>
public sealed class EmitirRecetaModel
{
    public List<PartidaRecetaModel> Partidas { get; init; } = [];
}

/// <summary>Una partida de la receta; la vía va como la API la espera, por ejemplo <c>ORAL</c>.</summary>
public sealed class PartidaRecetaModel
{
    public string ClaveMedicamento { get; init; } = string.Empty;

    public string Dosis { get; init; } = string.Empty;

    public string ViaAdministracion { get; init; } = string.Empty;

    public int FrecuenciaHoras { get; init; }

    public int DuracionDias { get; init; }

    public int Cantidad { get; init; }
}
