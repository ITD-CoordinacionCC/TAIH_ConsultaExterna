namespace ConsultaExterna.Api.Domain.Constantes;

/// <summary>Identidad de Consulta Externa en el hospital, según el contrato de integración.</summary>
public static class ModuloHospital
{
    public const string Codigo = "CE";
    public const string ClientId = "consulta-externa";

    /// <summary>Servicio que origina las solicitudes de estudio (ENV-006) y las referencias (ENV-002, ENV-008 y ENV-009).</summary>
    public const string ServicioOrigen = "CONSULTA_EXTERNA";
}
