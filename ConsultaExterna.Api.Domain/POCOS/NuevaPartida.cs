using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Medicamento que el médico agrega a la receta (CU-17).</summary>
public sealed record NuevaPartida(
    string ClaveMedicamento,
    string Dosis,
    ViaAdministracion ViaAdministracion,
    int FrecuenciaHoras,
    int DuracionDias,
    int Cantidad);
