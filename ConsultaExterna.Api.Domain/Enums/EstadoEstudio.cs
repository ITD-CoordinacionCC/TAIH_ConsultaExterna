namespace ConsultaExterna.Api.Domain.Enums;

/// <summary>Estado de un estudio en Imagenología (ENV-007); viaja como <c>SOLICITADA</c>, <c>EN_SALA</c>, <c>INTERPRETADA</c>, etc.</summary>
public enum EstadoEstudio
{
    Solicitada,
    Programada,
    Realizada,
    Interpretada,
    Cancelada,
    EnSala,
    Rechazada
}
