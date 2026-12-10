namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>
/// Código CIE-10 que se quiere registrar en una consulta: si ya está registrado en ella y si la
/// consulta ya tiene diagnóstico principal.
/// </summary>
public sealed class Cie10ParaDiagnostico
{
    public long Id { get; init; }

    public string Codigo { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;

    public bool Registrado { get; init; }

    public bool ConsultaTienePrincipal { get; init; }
}
