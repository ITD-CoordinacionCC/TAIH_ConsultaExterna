using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IConsultasRepository : IRepository<Consulta>
{
    /// <summary>
    /// Lee la consulta con el usuario de su médico y la bloquea hasta que termine la transacción;
    /// si no existe, <c>null</c>.
    /// </summary>
    Task<ConsultaParaDiagnostico?> BloquearParaDiagnosticoAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken);
}
