namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Medicamento del cuadro básico según Farmacia (FAR-1, ENV-004).</summary>
public sealed record Medicamento(string ClaveMedicamento, string NombreGenerico, string Presentacion, string ViaAdministracion);
