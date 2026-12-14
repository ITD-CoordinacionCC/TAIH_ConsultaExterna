using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/solicitudes-cita</c>.</summary>
public sealed class SolicitudesCitaService(HttpClient http) : ISolicitudesCitaService
{
    public async Task<ResultadoApi<List<SolicitudPendienteModel>>> ListarPendientesAsync(CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(RutasApi.SolicitudesCita, cancellationToken);
        return await LectorRespuestas.LeerListaAsync<SolicitudPendienteModel>(respuesta, cancellationToken);
    }
}
