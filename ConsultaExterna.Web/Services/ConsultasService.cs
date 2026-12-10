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

    public async Task<ResultadoApi<DiagnosticoRegistradoModel>> RegistrarDiagnosticoAsync(
        Guid claveConsulta,
        RegistrarDiagnosticoModel diagnostico,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Diagnosticos(claveConsulta), diagnostico, cancellationToken);
        return await LectorRespuestas.LeerAsync<DiagnosticoRegistradoModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<NotaEvolucionRegistradaModel>> RegistrarNotaEvolucionAsync(
        Guid claveConsulta,
        RegistrarNotaEvolucionModel nota,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.NotaEvolucion(claveConsulta), nota, cancellationToken);
        return await LectorRespuestas.LeerAsync<NotaEvolucionRegistradaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<AccionPreventivaRegistradaModel>> RegistrarAccionPreventivaAsync(
        Guid claveConsulta,
        RegistrarAccionPreventivaModel accion,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.AccionesPreventivas(claveConsulta), accion, cancellationToken);
        return await LectorRespuestas.LeerAsync<AccionPreventivaRegistradaModel>(respuesta, cancellationToken);
    }
}
