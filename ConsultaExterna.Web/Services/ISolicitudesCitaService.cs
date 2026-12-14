using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface ISolicitudesCitaService
{
    /// <summary>Solicitudes de cita de otros módulos que faltan por agendar, por fecha sugerida.</summary>
    Task<ResultadoApi<List<SolicitudPendienteModel>>> ListarPendientesAsync(CancellationToken cancellationToken);
}
