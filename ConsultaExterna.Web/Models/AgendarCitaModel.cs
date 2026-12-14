namespace ConsultaExterna.Web.Models;

/// <summary>Cuerpo de <c>POST api/interna/citas</c>.</summary>
public sealed class AgendarCitaModel
{
    public Guid ClavePaciente { get; init; }

    public Guid ClaveEspacio { get; init; }

    public string Motivo { get; init; } = string.Empty;

    /// <summary>Solicitud de cita de otro módulo que atiende la cita (REC-003); nula si no atiende ninguna.</summary>
    public Guid? ClaveSolicitud { get; init; }
}
