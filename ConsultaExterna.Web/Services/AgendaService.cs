using System.Globalization;
using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/agenda</c>.</summary>
public sealed class AgendaService(HttpClient http) : IAgendaService
{
    public async Task<ResultadoApi<List<CitaAgendaModel>>> ConsultarAsync(DateOnly fecha, CancellationToken cancellationToken)
    {
        var ruta = QueryHelpers.AddQueryString(RutasApi.Agenda, "fecha", fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        using var respuesta = await http.GetAsync(ruta, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<CitaAgendaModel>(respuesta, cancellationToken);
    }
}
