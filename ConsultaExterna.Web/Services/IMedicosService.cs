using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IMedicosService
{
    Task<ResultadoApi<List<MedicoModel>>> ListarAsync(CancellationToken cancellationToken);
}
