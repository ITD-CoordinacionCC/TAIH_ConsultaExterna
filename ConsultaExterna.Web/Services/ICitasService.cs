using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface ICitasService
{
    Task<ResultadoApi<CitaModel>> AgendarAsync(AgendarCitaModel cita, CancellationToken cancellationToken);
}
