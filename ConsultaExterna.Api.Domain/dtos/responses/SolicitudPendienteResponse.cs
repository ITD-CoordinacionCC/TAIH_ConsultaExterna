namespace ConsultaExterna.Api.Domain.dtos.responses;

/// <summary>Solicitud de cita que recepción tiene por agendar (REC-003).</summary>
public sealed record SolicitudPendienteResponse(
    Guid Clave,
    string Folio,
    string ModuloOrigen,
    string FolioReferencia,
    Guid ClavePaciente,
    EspecialidadResponse Especialidad,
    DateOnly FechaSugerida,
    string Motivo);
