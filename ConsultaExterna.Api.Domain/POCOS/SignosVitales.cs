namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Signos vitales de la valoración, en las unidades de ENV-003.</summary>
public sealed record SignosVitales(
    short TensionArterialSistolica,
    short TensionArterialDiastolica,
    short FrecuenciaCardiaca,
    short FrecuenciaRespiratoria,
    decimal Temperatura,
    short SaturacionOxigeno,
    decimal PesoKg,
    short TallaCm);
