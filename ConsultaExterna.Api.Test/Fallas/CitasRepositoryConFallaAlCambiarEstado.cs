using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Infrastructure.Repository;

namespace ConsultaExterna.Api.Test.Fallas;

/// <summary>Falla al cambiar el estado de la cita, cuando la consulta ya se guardó (CU-09): una falla a mitad del guardado.</summary>
public sealed class CitasRepositoryConFallaAlCambiarEstado : ICitasRepository
{
    public const string Mensaje = "Falla simulada al cambiar el estado de la cita.";

    private readonly CitasRepository real = new();

    public Task<List<Cita>> ListarAsync(DbConnection conexion, CancellationToken cancellationToken) =>
        real.ListarAsync(conexion, cancellationToken);

    public Task<Cita?> BloquearPorClaveAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken) =>
        real.BloquearPorClaveAsync(transaccion, clave, cancellationToken);

    public Task<Insertado> InsertarAsync(DbTransaction transaccion, Cita entidad, CancellationToken cancellationToken) =>
        real.InsertarAsync(transaccion, entidad, cancellationToken);

    public Task<List<CitaDetalle>> ListarAgendadasAsync(
        DbConnection conexion,
        Guid clavePaciente,
        DateOnly? fecha,
        CancellationToken cancellationToken) =>
        real.ListarAgendadasAsync(conexion, clavePaciente, fecha, cancellationToken);

    public Task<List<CitaDePaciente>> ListarDePacienteAsync(DbConnection conexion, Guid clavePaciente, CancellationToken cancellationToken) =>
        real.ListarDePacienteAsync(conexion, clavePaciente, cancellationToken);

    public Task<List<CitaAgenda>> ListarAgendaAsync(
        DbConnection conexion,
        Guid claveUsuario,
        DateOnly fecha,
        CancellationToken cancellationToken) =>
        real.ListarAgendaAsync(conexion, claveUsuario, fecha, cancellationToken);

    public Task<List<CitaIndicador>> ListarParaIndicadoresAsync(
        DbConnection conexion,
        FiltroIndicadores filtro,
        CancellationToken cancellationToken) =>
        real.ListarParaIndicadoresAsync(conexion, filtro, cancellationToken);

    public Task<CitaConFecha?> BloquearConFechaAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken) =>
        real.BloquearConFechaAsync(transaccion, clave, cancellationToken);

    public Task<CitaParaConsulta?> BloquearParaConsultaAsync(DbTransaction transaccion, Guid clave, CancellationToken cancellationToken) =>
        real.BloquearParaConsultaAsync(transaccion, clave, cancellationToken);

    public Task CambiarEstadoAsync(DbTransaction transaccion, long citaId, EstadoCita estado, CancellationToken cancellationToken) =>
        throw new InvalidOperationException(Mensaje);

    public Task CambiarEspacioAsync(DbTransaction transaccion, long citaId, long espacioId, CancellationToken cancellationToken) =>
        real.CambiarEspacioAsync(transaccion, citaId, espacioId, cancellationToken);

    public Task CancelarAsync(
        DbTransaction transaccion,
        long citaId,
        string motivo,
        DateTimeOffset canceladaEn,
        CancellationToken cancellationToken) =>
        real.CancelarAsync(transaccion, citaId, motivo, canceladaEn, cancellationToken);

    public Task RegistrarLlegadaAsync(DbTransaction transaccion, long citaId, DateTimeOffset llegadaEn, CancellationToken cancellationToken) =>
        real.RegistrarLlegadaAsync(transaccion, citaId, llegadaEn, cancellationToken);
}
