using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/procedimientos-quirurgicos</c>: el catálogo de Quirófano.</summary>
public sealed class ProcedimientosQuirurgicosService(HttpClient http) : IProcedimientosQuirurgicosService
{
    public async Task<ResultadoApi<List<ProcedimientoQuirurgicoModel>>> ListarAsync(CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(RutasApi.ProcedimientosQuirurgicos, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<ProcedimientoQuirurgicoModel>(respuesta, cancellationToken);
    }
}
