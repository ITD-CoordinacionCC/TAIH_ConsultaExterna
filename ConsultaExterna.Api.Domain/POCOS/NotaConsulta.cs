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

    /// <summary>Los estudios solicitados en la consulta (CU-14), en el orden en que se solicitaron.</summary>
    public List<EstudioNota> Estudios { get; init; } = [];

    public List<ReferenciaNota> Referencias { get; init; } = [];

    public bool TienePrincipal => Diagnosticos.Exists(diagnostico => diagnostico.Tipo == TipoDiagnostico.Principal);
}

public sealed record DiagnosticoNota(string CodigoCie10, string Descripcion, TipoDiagnostico Tipo, CertezaDiagnostico Certeza);

public sealed record EvolucionNota(string Evolucion, RespuestaTratamiento RespuestaTratamiento, string AjusteTratamiento);

public sealed record AccionPreventivaNota(TipoAccionPreventiva Tipo, string Descripcion, string? Resultado);

public sealed record RecetaNota(string Folio, List<NuevaPartida> Partidas);

/// <summary>Estudio de la nota como lo pide ENV-003: el folio que le dio Imagenología, el tipo y la región.</summary>
public sealed record EstudioNota(string FolioSolicitud, TipoEstudio TipoEstudio, string RegionAnatomica);

/// <summary>Referencia a otro servicio (CU-18), como copia informativa de la nota: el folio del destino, el destino y el motivo.</summary>
public sealed record ReferenciaNota(string FolioSolicitud, ServicioDestino ServicioDestino, string Motivo);
