namespace ConsultaExterna.Api.Test.config;

/// <summary>
/// API configurada con una llave distinta de la común del hospital: Trabajo Social falso rechaza
/// sus tokens de servicio con 401, como lo haría el módulo real.
/// </summary>
public sealed class FabricaApiOtraLlave : FabricaApi
{
    public const string OtraLlave = "llave-distinta-de-la-comun-del-hospital-solo-para-esta-prueba-de-ce";

    protected override void Ajustar(Dictionary<string, string> ajustes) => ajustes["Jwt:LlaveFirma"] = OtraLlave;
}
