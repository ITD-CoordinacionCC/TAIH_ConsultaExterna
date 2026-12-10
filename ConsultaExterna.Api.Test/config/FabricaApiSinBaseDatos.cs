namespace ConsultaExterna.Api.Test.config;

/// <summary>API cuya base de datos no responde, para probar el 500 y la verificación de salud.</summary>
public sealed class FabricaApiSinBaseDatos : FabricaApi
{
    private const string ServidorInexistente = "Host=127.0.0.1;Port=1;Database=inexistente;Username=nadie;Timeout=3";

    protected override void Ajustar(Dictionary<string, string> ajustes)
    {
        ajustes["ConnectionStrings:Escritura"] = ServidorInexistente;
        ajustes["ConnectionStrings:Lectura"] = ServidorInexistente;
    }
}
