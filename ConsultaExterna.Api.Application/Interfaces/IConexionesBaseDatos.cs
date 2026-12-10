using System.Data.Common;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>Abre conexiones a la principal (commands) o a la réplica (queries).</summary>
public interface IConexionesBaseDatos
{
    Task<DbConnection> AbrirEscrituraAsync(CancellationToken cancellationToken);

    Task<DbConnection> AbrirLecturaAsync(CancellationToken cancellationToken);
}
