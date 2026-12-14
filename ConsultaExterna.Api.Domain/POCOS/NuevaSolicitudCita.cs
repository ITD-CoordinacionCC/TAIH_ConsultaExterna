namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Solicitud de cita ya validada, con los textos sin espacios a los lados.</summary>
public sealed record NuevaSolicitudCita(
    string ModuloOrigen,
    string FolioReferencia,
    Guid ClavePaciente,
    string Especialidad,
    DateOnly FechaSugerida,
    string Motivo);
