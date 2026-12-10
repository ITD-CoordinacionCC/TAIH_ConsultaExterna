namespace ConsultaExterna.Api.Test.config;

/// <summary>Límite bajo en el token para probar el 429 sin afectar a las demás pruebas.</summary>
public sealed class FabricaApiLimiteToken : FabricaApi
{
    public const int PermisosToken = 2;

    protected override void Ajustar(Dictionary<string, string> ajustes)
    {
        ajustes["LimitesSolicitudes:Token:Permisos"] = PermisosToken.ToString();
        ajustes["LimitesSolicitudes:Token:VentanaSegundos"] = "60";
    }
}
