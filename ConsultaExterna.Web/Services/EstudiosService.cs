using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/estudios/{clave}</c>.</summary>
public sealed class EstudiosService(HttpClient http) : IEstudiosService
{
    public async Task<ResultadoApi<ResultadoEstudioModel>> ConsultarResultadoAsync(Guid claveEstudio, CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(RutasApi.ResultadoEstudio(claveEstudio), cancellationToken);
        return await LectorRespuestas.LeerAsync<ResultadoEstudioModel>(respuesta, cancellationToken);
    }
}
