using ConsultaExterna.Api.Test.config;

namespace ConsultaExterna.Web.Test.config;

/// <summary>API de pruebas con su propia base, para no chocar con las pruebas de la API.</summary>
public sealed class FabricaApiParaWeb : FabricaApi
{
    protected override string NombreBaseDatos => "consultaexterna_pruebas_web";
}
