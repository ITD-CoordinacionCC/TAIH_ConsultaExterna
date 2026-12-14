namespace ConsultaExterna.Web.Models;

/// <summary>Solicitud de cita de otro módulo que recepción tiene por agendar (REC-003).</summary>
public sealed record SolicitudPendienteModel(
    Guid Clave,
    string Folio,
    string ModuloOrigen,
    string FolioReferencia,
    Guid ClavePaciente,
    EspecialidadModel Especialidad,
    DateOnly FechaSugerida,
    string Motivo);
