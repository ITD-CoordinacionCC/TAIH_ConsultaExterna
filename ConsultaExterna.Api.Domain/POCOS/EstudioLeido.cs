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
