using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IConsultasService
{
    Task<ResultadoApi<ConsultaIniciadaModel>> IniciarAsync(IniciarConsultaModel consulta, CancellationToken cancellationToken);
}
