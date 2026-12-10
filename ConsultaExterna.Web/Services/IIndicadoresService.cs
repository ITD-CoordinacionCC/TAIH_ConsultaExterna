using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IIndicadoresService
{
    Task<ResultadoApi<List<IndicadoresEspecialidadModel>>> ConsultarAsync(
        DateOnly desde,
        DateOnly hasta,
        Guid? claveEspecialidad,
        CancellationToken cancellationToken);
}
