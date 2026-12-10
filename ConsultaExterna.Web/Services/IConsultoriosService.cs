using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IConsultoriosService
{
    Task<ResultadoApi<List<ConsultorioModel>>> ListarAsync(CancellationToken cancellationToken);
}
