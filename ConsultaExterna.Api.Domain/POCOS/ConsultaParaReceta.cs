namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Lo que la receta necesita de su consulta (CU-17): el paciente, el médico y su cédula, el folio de la nota y si ya tiene receta.</summary>
public sealed class ConsultaParaReceta
{
    public Guid ClavePaciente { get; init; }

    /// <summary>Clave pública del médico; viaja como <c>medicoPersonalUuid</c> mientras no tenga uno de Trabajo Social.</summary>
    public Guid ClaveMedico { get; init; }

    public string CedulaMedico { get; init; } = string.Empty;

    public string FolioNota { get; init; } = string.Empty;

    public bool TieneReceta { get; init; }
}
