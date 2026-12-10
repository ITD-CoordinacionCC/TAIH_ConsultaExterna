using System.Net.Http.Json;
using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>POST api/interna/horarios</c>.</summary>
public sealed class HorariosService(HttpClient http) : IHorariosService
{
    public async Task<ResultadoApi<HorarioModel>> ProgramarAsync(
        ProgramarHorarioModel horario,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Horarios, horario, cancellationToken);
        return await LectorRespuestas.LeerAsync<HorarioModel>(respuesta, cancellationToken);
    }
}
