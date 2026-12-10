using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/medicos</c>.</summary>
public sealed class MedicosService(HttpClient http) : IMedicosService
{
    public async Task<ResultadoApi<List<MedicoModel>>> ListarAsync(CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(RutasApi.Medicos, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<MedicoModel>(respuesta, cancellationToken);
    }
}
