using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using Dapper;
using C = ConsultaExterna.Api.Domain.Entidades.Usuario.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class UsuariosRepository : Repository<Usuario>, IUsuariosRepository
{
    /// <summary>La contraseña se compara con <c>crypt</c> de pgcrypto; el hash nunca sale de la base.</summary>
    private static readonly string ConsultaPorCredenciales =
        $"SELECT {C.Clave.Nombre}, {C.Nombre.Nombre}, {C.Rol.Nombre} FROM {Usuario.Tabla} " +
        $"WHERE {C.NombreUsuario.Nombre} = @{C.NombreUsuario.Nombre} " +
        $"AND {C.ContrasenaHash.Nombre} = crypt(@{Usuario.Contrasena.Nombre}, {C.ContrasenaHash.Nombre})";

    public async Task<Usuario?> ObtenerPorCredencialesAsync(
        DbConnection conexion,
        string nombreUsuario,
        string contrasena,
        CancellationToken cancellationToken)
    {
        var parametros = Parametros((C.NombreUsuario, nombreUsuario), (Usuario.Contrasena, contrasena));
        var comando = new CommandDefinition(ConsultaPorCredenciales, parametros, cancellationToken: cancellationToken);
        return await conexion.QuerySingleOrDefaultAsync<Usuario>(comando);
    }
}
