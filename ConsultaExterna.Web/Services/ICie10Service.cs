using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface ICie10Service
{
    Task<ResultadoApi<List<Cie10Model>>> ListarAsync(CancellationToken cancellationToken);
}
