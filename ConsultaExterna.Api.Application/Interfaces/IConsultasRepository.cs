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
    /// Lo necesario para armar la nota de la consulta (CU-19): la valoración, el paciente, el médico y
    /// sus diagnósticos (el principal primero), su nota de evolución y sus acciones preventivas.
    /// </summary>
    Task<NotaConsulta> LeerNotaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken);

    /// <summary>Pasa la consulta a <c>Cerrada</c> con los datos del cierre, dentro de la transacción.</summary>
    Task CerrarAsync(DbTransaction transaccion, long consultaId, CierreConsulta cierre, CancellationToken cancellationToken);

    /// <summary>
    /// Una página de las consultas del paciente, de la más reciente a la más antigua, con su médico
    /// y una fila por diagnóstico (el principal primero); las filas de cada consulta van seguidas. Con
    /// ellas, los estudios solicitados en esas consultas, en el orden en que se solicitaron.
    /// </summary>
    Task<HistorialLeido> ListarHistorialAsync(
        DbConnection conexion,
        Guid clavePaciente,
        int pagina,
        CancellationToken cancellationToken);

    /// <summary>
    /// La consulta con su paciente, su médico, su especialidad, su cierre y sus diagnósticos (el
    /// principal primero), para su hoja de indicaciones (CU-20); si no existe, <c>null</c>.
    /// </summary>
    Task<HojaIndicaciones?> LeerHojaIndicacionesAsync(DbConnection conexion, Guid clave, CancellationToken cancellationToken);
}
