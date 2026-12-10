using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/especialidades</c>.</summary>
public sealed class EspecialidadesService(HttpClient http) : IEspecialidadesService
{
    public async Task<ResultadoApi<List<EspecialidadModel>>> ListarAsync(CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(RutasApi.Especialidades, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<EspecialidadModel>(respuesta, cancellationToken);
    }
}
