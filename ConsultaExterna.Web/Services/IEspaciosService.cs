using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IEspaciosService
{
    Task<ResultadoApi<List<EspacioDisponibleModel>>> ConsultarDisponibilidadAsync(
        Guid claveEspecialidad,
        DateOnly fecha,
        Guid? claveMedico,
        CancellationToken cancellationToken);
}
