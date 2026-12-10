using System.Net.Http.Json;
using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>api/interna/citas</c>.</summary>
public sealed class CitasService(HttpClient http) : ICitasService
{
    public const string ParametroPaciente = "clavePaciente";
    public const string ParametroSoloHoy = "soloHoy";

    public async Task<ResultadoApi<CitaModel>> AgendarAsync(AgendarCitaModel cita, CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Citas, cita, cancellationToken);
        return await LectorRespuestas.LeerAsync<CitaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<List<CitaModel>>> ListarDePacienteAsync(
        Guid clavePaciente,
        bool soloHoy,
        CancellationToken cancellationToken)
    {
        var ruta = QueryHelpers.AddQueryString(RutasApi.Citas, new Dictionary<string, string?>
        {
            [ParametroPaciente] = clavePaciente.ToString(),
            [ParametroSoloHoy] = soloHoy.ToString(),
        });
        using var respuesta = await http.GetAsync(ruta, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<CitaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<CitaModel>> ReprogramarAsync(Guid claveCita, Guid claveEspacio, CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(
            RutasApi.Reprogramacion(claveCita), new ReprogramarCitaModel { ClaveEspacio = claveEspacio }, cancellationToken);
        return await LectorRespuestas.LeerAsync<CitaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<LlegadaCitaModel>> RegistrarLlegadaAsync(Guid claveCita, CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsync(RutasApi.Llegada(claveCita), null, cancellationToken);
        return await LectorRespuestas.LeerAsync<LlegadaCitaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<CitaCanceladaModel>> CancelarAsync(Guid claveCita, string motivo, CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(
            RutasApi.Cancelacion(claveCita), new CancelarCitaModel { Motivo = motivo }, cancellationToken);
        return await LectorRespuestas.LeerAsync<CitaCanceladaModel>(respuesta, cancellationToken);
    }
}
