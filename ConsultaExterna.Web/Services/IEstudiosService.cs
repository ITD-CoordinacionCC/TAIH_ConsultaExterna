using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IEstudiosService
{
    Task<ResultadoApi<ResultadoEstudioModel>> ConsultarResultadoAsync(Guid claveEstudio, CancellationToken cancellationToken);
}
