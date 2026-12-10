using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface ICitasService
{
    Task<ResultadoApi<CitaModel>> AgendarAsync(AgendarCitaModel cita, CancellationToken cancellationToken);

    /// <summary>Citas agendadas del paciente; con <paramref name="soloHoy"/>, solo las de hoy.</summary>
    Task<ResultadoApi<List<CitaModel>>> ListarDePacienteAsync(Guid clavePaciente, bool soloHoy, CancellationToken cancellationToken);

    Task<ResultadoApi<CitaModel>> ReprogramarAsync(Guid claveCita, Guid claveEspacio, CancellationToken cancellationToken);

    Task<ResultadoApi<LlegadaCitaModel>> RegistrarLlegadaAsync(Guid claveCita, CancellationToken cancellationToken);

    Task<ResultadoApi<CitaCanceladaModel>> CancelarAsync(Guid claveCita, string motivo, CancellationToken cancellationToken);
}
