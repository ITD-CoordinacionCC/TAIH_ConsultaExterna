namespace ConsultaExterna.Web.Models;

/// <summary>Medicamento del cuadro básico; <c>HayExistencia</c> es nula si Farmacia no la informó.</summary>
public sealed record MedicamentoModel(
    string ClaveMedicamento,
    string NombreGenerico,
    string Presentacion,
    string ViaAdministracion,
    bool? HayExistencia);
