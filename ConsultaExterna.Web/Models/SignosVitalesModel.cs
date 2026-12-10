namespace ConsultaExterna.Web.Models;

/// <summary>Signos vitales que se envían a <c>POST api/interna/consultas</c>, en las unidades de ENV-003.</summary>
public sealed class SignosVitalesModel
{
    public short TensionArterialSistolica { get; init; }

    public short TensionArterialDiastolica { get; init; }

    public short FrecuenciaCardiaca { get; init; }

    public short FrecuenciaRespiratoria { get; init; }

    public decimal Temperatura { get; init; }

    public short SaturacionOxigeno { get; init; }

    public decimal PesoKg { get; init; }

    public short TallaCm { get; init; }
}
