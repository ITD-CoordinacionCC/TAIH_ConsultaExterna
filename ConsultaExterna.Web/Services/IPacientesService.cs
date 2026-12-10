using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IPacientesService
{
    Task<ResultadoApi<PacienteModel>> BuscarPorCurpAsync(string curp, CancellationToken cancellationToken);
}
