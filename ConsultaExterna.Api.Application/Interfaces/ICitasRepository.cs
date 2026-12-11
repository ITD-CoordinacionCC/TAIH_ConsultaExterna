using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface ICitasRepository : IRepository<Cita>
{
    /// <summary>Citas agendadas del paciente, ordenadas por fecha y hora; con fecha, solo las de ese día.</summary>
    Task<List<CitaDetalle>> ListarAgendadasAsync(
        DbConnection conexion,
        Guid clavePaciente,
        DateOnly? fecha,
        CancellationToken cancellationToken);

    /// <summary>Todas las citas del paciente, en cualquier estado, ordenadas por fecha y hora.</summary>
    Task<List<CitaDePaciente>> ListarDePacienteAsync(DbConnection conexion, Guid clavePaciente, CancellationToken cancellationToken);

    /// <summary>Citas no canceladas del médico que es el usuario indicado en esa fecha, ordenadas por hora.</summary>
    Task<List<CitaAgenda>> ListarAgendaAsync(
        DbConnection conexion,
        Guid claveUsuario,
        DateOnly fecha,
        CancellationToken cancellationToken);

    /// <summary>Lee la cita con la fecha de su espacio y la bloquea hasta que termine la transacción; si no existe, <c>null</c>.</summary>
    Task<CitaConFecha?> BloquearConFechaAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken);

    /// <summary>Mueve la cita a otro espacio dentro de la transacción.</summary>
    Task CambiarEspacioAsync(DbTransaction transaccion, long citaId, long espacioId, CancellationToken cancellationToken);

    /// <summary>
    /// Lee la cita con el usuario de su médico y si ya tiene consulta, y la bloquea hasta que termine
    /// la transacción; si no existe, <c>null</c>.
    /// </summary>
    Task<CitaParaConsulta?> BloquearParaConsultaAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken);

    /// <summary>Cambia el estado de la cita dentro de la transacción.</summary>
    Task CambiarEstadoAsync(DbTransaction transaccion, long citaId, EstadoCita estado, CancellationToken cancellationToken);

    /// <summary>Pasa la cita a <c>Cancelada</c> con su motivo y el momento de la cancelación, dentro de la transacción.</summary>
    Task CancelarAsync(DbTransaction transaccion, long citaId, string motivo, DateTimeOffset canceladaEn, CancellationToken cancellationToken);

    /// <summary>Pasa la cita a <c>EnEspera</c> con su hora de llegada, dentro de la transacción.</summary>
    Task RegistrarLlegadaAsync(DbTransaction transaccion, long citaId, DateTimeOffset llegadaEn, CancellationToken cancellationToken);

    /// <summary>Las citas cuya fecha está en el rango, de cualquier estado, con su especialidad y su consulta, si se inició (CU-21).</summary>
    Task<List<CitaIndicador>> ListarParaIndicadoresAsync(DbConnection conexion, FiltroIndicadores filtro, CancellationToken cancellationToken);
}
