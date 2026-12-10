namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>
/// Medicamento del cuadro básico de Farmacia. <c>HayExistencia</c> es nula cuando Farmacia no pudo
/// informar la existencia de ese medicamento.
/// </summary>
public sealed record MedicamentoResponse(
    string ClaveMedicamento,
    string NombreGenerico,
    string Presentacion,
    string ViaAdministracion,
    bool? HayExistencia);
