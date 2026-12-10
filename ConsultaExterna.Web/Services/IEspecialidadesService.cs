using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IEspecialidadesService
{
    Task<ResultadoApi<List<EspecialidadModel>>> ListarAsync(CancellationToken cancellationToken);
}
