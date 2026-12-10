namespace ConsultaExterna.Api.Domain.Constantes;

public static class Limites
{
    public const int DuracionMinimaMinutos = 1;

    /// <summary>Un horario cabe en un solo día, así que ningún espacio dura más que eso.</summary>
    public const int DuracionMaximaMinutos = 24 * 60;
}
