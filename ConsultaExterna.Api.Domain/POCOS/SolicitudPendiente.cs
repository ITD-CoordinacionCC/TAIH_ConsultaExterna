namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Solicitud de cita sin cita, o cuya cita se canceló, con su especialidad.</summary>
public sealed class SolicitudPendiente
{
    public Guid Clave { get; init; }

    public string Folio { get; init; } = string.Empty;

    public string ModuloOrigen { get; init; } = string.Empty;

    public string FolioReferencia { get; init; } = string.Empty;

    public Guid ClavePaciente { get; init; }

    public Guid ClaveEspecialidad { get; init; }

    public string Especialidad { get; init; } = string.Empty;

    public DateOnly FechaSugerida { get; init; }

    public string Motivo { get; init; } = string.Empty;
}
