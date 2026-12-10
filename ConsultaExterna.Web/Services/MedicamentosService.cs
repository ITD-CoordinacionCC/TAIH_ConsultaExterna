using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/medicamentos</c>.</summary>
public sealed class MedicamentosService(HttpClient http) : IMedicamentosService
{
    public async Task<ResultadoApi<List<MedicamentoModel>>> BuscarAsync(string busqueda, CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(QueryHelpers.AddQueryString(RutasApi.Medicamentos, "busqueda", busqueda), cancellationToken);
        return await LectorRespuestas.LeerListaAsync<MedicamentoModel>(respuesta, cancellationToken);
    }
}
