using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface ICitasService
{
    Task<ResultadoApi<CitaModel>> AgendarAsync(AgendarCitaModel cita, CancellationToken cancellationToken);

    Task<ResultadoApi<List<CitaModel>>> ListarDePacienteAsync(Guid clavePaciente, CancellationToken cancellationToken);

    Task<ResultadoApi<CitaModel>> ReprogramarAsync(Guid claveCita, Guid claveEspacio, CancellationToken cancellationToken);
}
