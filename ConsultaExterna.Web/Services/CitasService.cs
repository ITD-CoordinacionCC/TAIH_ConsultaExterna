using System.Net.Http.Json;
using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>POST api/interna/citas</c>.</summary>
public sealed class CitasService(HttpClient http) : ICitasService
{
    public async Task<ResultadoApi<CitaModel>> AgendarAsync(AgendarCitaModel cita, CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Citas, cita, cancellationToken);
        return await LectorRespuestas.LeerAsync<CitaModel>(respuesta, cancellationToken);
    }
}
