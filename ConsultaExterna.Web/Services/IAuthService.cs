using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IAuthService
{
    Task<ResultadoApi<TokenModel>> IniciarSesionAsync(CredencialesModel credenciales, CancellationToken cancellationToken);
}
