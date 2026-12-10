using System.Net.Http.Json;
using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>api/interna/citas</c>.</summary>
public sealed class CitasService(HttpClient http) : ICitasService
{
    public const string ParametroPaciente = "clavePaciente";

    public async Task<ResultadoApi<CitaModel>> AgendarAsync(AgendarCitaModel cita, CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Citas, cita, cancellationToken);
        return await LectorRespuestas.LeerAsync<CitaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<List<CitaModel>>> ListarDePacienteAsync(Guid clavePaciente, CancellationToken cancellationToken)
    {
        var ruta = QueryHelpers.AddQueryString(RutasApi.Citas, ParametroPaciente, clavePaciente.ToString());
        using var respuesta = await http.GetAsync(ruta, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<CitaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<CitaModel>> ReprogramarAsync(Guid claveCita, Guid claveEspacio, CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(
            RutasApi.Reprogramacion(claveCita), new ReprogramarCitaModel { ClaveEspacio = claveEspacio }, cancellationToken);
        return await LectorRespuestas.LeerAsync<CitaModel>(respuesta, cancellationToken);
    }
}
