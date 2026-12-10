using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/cie10</c>.</summary>
public sealed class Cie10Service(HttpClient http) : ICie10Service
{
    public async Task<ResultadoApi<List<Cie10Model>>> ListarAsync(CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(RutasApi.Cie10, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<Cie10Model>(respuesta, cancellationToken);
    }
}
