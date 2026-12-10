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

    /// <summary>Siguiente número para el folio de la nota de una consulta nueva (CU-09).</summary>
    Task<long> SiguienteNumeroNotaAsync(DbTransaction transaccion, CancellationToken cancellationToken);

    /// <summary>
    /// Una página de las consultas del paciente, de la más reciente a la más antigua, con su médico
    /// y una fila por diagnóstico (el principal primero); las filas de cada consulta van seguidas.
    /// </summary>
    Task<List<FilaHistorial>> ListarHistorialAsync(
        DbConnection conexion,
        Guid clavePaciente,
        int pagina,
        CancellationToken cancellationToken);
}
