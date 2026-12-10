using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/consultorios</c>.</summary>
public sealed class ConsultoriosService(HttpClient http) : IConsultoriosService
{
    public async Task<ResultadoApi<List<ConsultorioModel>>> ListarAsync(CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(RutasApi.Consultorios, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<ConsultorioModel>(respuesta, cancellationToken);
    }
}
