namespace ConsultaExterna.Api.Test.config;

/// <summary>API sin el token de la cuenta de servicio de Trabajo Social: sus solicitudes van sin <c>Authorization</c>.</summary>
public sealed class FabricaApiSinTokenTrabajoSocial : FabricaApi
{
    protected override void Ajustar(Dictionary<string, string> ajustes) =>
        ajustes["Modulos:TrabajoSocial:Token"] = string.Empty;
}
