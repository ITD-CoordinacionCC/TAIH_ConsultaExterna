using System.Net.Http.Json;
using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>api/interna/consultas</c>.</summary>
public sealed class ConsultasService(HttpClient http) : IConsultasService
{
    public async Task<ResultadoApi<ConsultaIniciadaModel>> IniciarAsync(IniciarConsultaModel consulta, CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Consultas, consulta, cancellationToken);
        return await LectorRespuestas.LeerAsync<ConsultaIniciadaModel>(respuesta, cancellationToken);
    }
}
