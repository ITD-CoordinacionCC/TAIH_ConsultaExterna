using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Estudio solicitado como se lee de la base (CU-14), con su clave para consultar su resultado.</summary>
public class EstudioLeido
{
    public Guid Clave { get; init; }

    public TipoEstudio TipoEstudio { get; init; }

    public string RegionAnatomica { get; init; } = string.Empty;

    public PrioridadEstudio Prioridad { get; init; }

    public string FolioImagenologia { get; init; } = string.Empty;

    public EstudioSolicitadoResponse AEstudio() => new(Clave, TipoEstudio, RegionAnatomica, Prioridad, FolioImagenologia);
}

/// <summary>Estudio leído con la clave de su consulta, para repartirlo en el historial (CU-13).</summary>
public sealed class EstudioDeConsulta : EstudioLeido
{
    public Guid ClaveConsulta { get; init; }
}
