using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Commands.AgendarCita;

/// <summary>Acceso a datos del CU-04: la conexión de escritura y los repositorios que comparten su transacción.</summary>
public sealed class DatosCita(IConexionesBaseDatos conexiones, IEspaciosRepository espacios, IRepository<Cita> citas)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IEspaciosRepository Espacios => espacios;

    public IRepository<Cita> Citas => citas;
}
