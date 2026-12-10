using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IMedicamentosService
{
    /// <summary>Medicamentos del cuadro básico que coinciden con el texto, con su existencia.</summary>
    Task<ResultadoApi<List<MedicamentoModel>>> BuscarAsync(string busqueda, CancellationToken cancellationToken);
}
