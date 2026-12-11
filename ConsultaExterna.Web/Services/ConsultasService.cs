using System.Globalization;
using System.Net.Http.Json;
using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>api/interna/consultas</c> y del historial de consultas del paciente.</summary>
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

    public async Task<ResultadoApi<ConsultaCerradaModel>> CerrarAsync(
        Guid claveConsulta,
        CerrarConsultaModel cierre,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Cierre(claveConsulta), cierre, cancellationToken);
        return await LectorRespuestas.LeerAsync<ConsultaCerradaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<AccionPreventivaRegistradaModel>> RegistrarAccionPreventivaAsync(
        Guid claveConsulta,
        RegistrarAccionPreventivaModel accion,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.AccionesPreventivas(claveConsulta), accion, cancellationToken);
        return await LectorRespuestas.LeerAsync<AccionPreventivaRegistradaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<RecetaModel>> EmitirRecetaAsync(
        Guid claveConsulta,
        EmitirRecetaModel receta,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Receta(claveConsulta), receta, cancellationToken);
        return await LectorRespuestas.LeerAsync<RecetaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<SolicitudEstudioModel>> SolicitarEstudioAsync(
        Guid claveConsulta,
        SolicitarEstudioModel estudio,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Estudios(claveConsulta), estudio, cancellationToken);
        return await LectorRespuestas.LeerAsync<SolicitudEstudioModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<ReferenciaModel>> ReferirPacienteAsync(
        Guid claveConsulta,
        ReferirPacienteModel referencia,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.PostAsJsonAsync(RutasApi.Referencias(claveConsulta), referencia, cancellationToken);
        return await LectorRespuestas.LeerAsync<ReferenciaModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<HojaIndicacionesModel>> ConsultarHojaIndicacionesAsync(
        Guid claveConsulta,
        CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(RutasApi.HojaIndicaciones(claveConsulta), cancellationToken);
        return await LectorRespuestas.LeerAsync<HojaIndicacionesModel>(respuesta, cancellationToken);
    }

    public async Task<ResultadoApi<List<ConsultaHistorialModel>>> ConsultarHistorialAsync(
        Guid clavePaciente,
        int pagina,
        CancellationToken cancellationToken)
    {
        var ruta = QueryHelpers.AddQueryString(
            RutasApi.HistorialPaciente(clavePaciente), "pagina", pagina.ToString(CultureInfo.InvariantCulture));
        using var respuesta = await http.GetAsync(ruta, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<ConsultaHistorialModel>(respuesta, cancellationToken);
    }
}
