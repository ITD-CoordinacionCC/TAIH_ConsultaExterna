using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface ICitasRepository : IRepository<Cita>
{
    /// <summary>Citas agendadas del paciente, ordenadas por fecha y hora.</summary>
    Task<List<CitaDetalle>> ListarAgendadasAsync(DbConnection conexion, Guid clavePaciente, CancellationToken cancellationToken);

    /// <summary>Mueve la cita a otro espacio dentro de la transacción.</summary>
    Task CambiarEspacioAsync(DbTransaction transaccion, long citaId, long espacioId, CancellationToken cancellationToken);
}
