using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IConsultasRepository : IRepository<Consulta>
{
    /// <summary>
    /// Lee la consulta con su tipo y el usuario de su médico, y la bloquea hasta que termine la
    /// transacción; si no existe, <c>null</c>.
    /// </summary>
    Task<ConsultaParaRegistro?> BloquearParaRegistroAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken);
}
