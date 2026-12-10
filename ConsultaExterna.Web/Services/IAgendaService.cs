using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IAgendaService
{
    /// <summary>Citas del médico de la sesión en la fecha.</summary>
    Task<ResultadoApi<List<CitaAgendaModel>>> ConsultarAsync(DateOnly fecha, CancellationToken cancellationToken);
}
