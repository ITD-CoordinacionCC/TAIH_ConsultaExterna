using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Datos de la consulta para armar su nota (CU-19), leídos de la base: la valoración inicial, el
/// paciente, el médico, la cita y lo que se registró en ella.
/// </summary>
public sealed class NotaConsulta
{
    public long CitaId { get; init; }

    public string FolioNota { get; init; } = string.Empty;

    public Guid ClavePaciente { get; init; }

    /// <summary>Clave pública del médico; va como autor mientras Trabajo Social no dé su <c>personalUuid</c>.</summary>
    public Guid ClaveMedico { get; init; }

    public string Especialidad { get; init; } = string.Empty;

    public DateTimeOffset InicioEn { get; init; }

    public Valoracion Valoracion { get; init; } = null!;

    public List<DiagnosticoNota> Diagnosticos { get; init; } = [];

    public EvolucionNota? NotaEvolucion { get; init; }

    public List<AccionPreventivaNota> AccionesPreventivas { get; init; } = [];

    /// <summary>La receta de la consulta (CU-17); nula si no tiene.</summary>
    public RecetaNota? Receta { get; init; }

    public bool TienePrincipal => Diagnosticos.Exists(diagnostico => diagnostico.Tipo == TipoDiagnostico.Principal);
}

public sealed record DiagnosticoNota(string CodigoCie10, string Descripcion, TipoDiagnostico Tipo, CertezaDiagnostico Certeza);

public sealed record EvolucionNota(string Evolucion, RespuestaTratamiento RespuestaTratamiento, string AjusteTratamiento);

public sealed record AccionPreventivaNota(TipoAccionPreventiva Tipo, string Descripcion, string? Resultado);

public sealed record RecetaNota(string Folio, List<NuevaPartida> Partidas);
