using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IHorariosService
{
    Task<ResultadoApi<HorarioModel>> ProgramarAsync(ProgramarHorarioModel horario, CancellationToken cancellationToken);
}
