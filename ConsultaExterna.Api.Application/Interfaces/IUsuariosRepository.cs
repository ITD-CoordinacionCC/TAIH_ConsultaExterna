using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IUsuariosRepository : IRepository<Usuario>
{
    /// <summary>Regresa el usuario si la contraseña coincide con su hash; si no, <c>null</c>.</summary>
    Task<Usuario?> ObtenerPorCredencialesAsync(
        DbConnection conexion,
        string nombreUsuario,
        string contrasena,
        CancellationToken cancellationToken);
}
