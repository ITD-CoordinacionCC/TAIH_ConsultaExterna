using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface ISolicitudesCitaRepository : IRepository<SolicitudCita>
{
    /// <summary>La llave de la especialidad con ese nombre en el catálogo, o nula si no existe.</summary>
    Task<long?> LeerEspecialidadAsync(DbTransaction transaccion, string nombre, CancellationToken cancellationToken);

    /// <summary>Si el módulo ya mandó una solicitud con ese folio de referencia.</summary>
    Task<bool> ExisteAsync(DbTransaction transaccion, string moduloOrigen, string folioReferencia, CancellationToken cancellationToken);

    /// <summary>El siguiente número del folio de las solicitudes de cita.</summary>
    Task<long> SiguienteNumeroAsync(DbTransaction transaccion, CancellationToken cancellationToken);

    /// <summary>La solicitud con ese folio y la fecha de su cita, si no se canceló; nula si no existe.</summary>
    Task<SolicitudCitaLeida?> LeerPorFolioAsync(DbConnection conexion, string folio, CancellationToken cancellationToken);

    /// <summary>Las solicitudes sin cita, o cuya cita se canceló, por fecha sugerida y en el orden en que llegaron.</summary>
    Task<List<SolicitudPendiente>> ListarPendientesAsync(DbConnection conexion, CancellationToken cancellationToken);

    /// <summary>Lee la solicitud y la bloquea hasta que termine la transacción; si no existe, <c>null</c>.</summary>
    Task<SolicitudParaCita?> BloquearParaCitaAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken);

    /// <summary>Liga la solicitud a la cita que la atiende, dentro de la transacción.</summary>
    Task LigarCitaAsync(DbTransaction transaccion, Guid clave, long citaId, CancellationToken cancellationToken);
}
