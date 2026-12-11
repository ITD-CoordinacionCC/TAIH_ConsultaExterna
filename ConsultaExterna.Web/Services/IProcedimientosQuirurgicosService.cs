using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IProcedimientosQuirurgicosService
{
    Task<ResultadoApi<List<ProcedimientoQuirurgicoModel>>> ListarAsync(CancellationToken cancellationToken);
}
