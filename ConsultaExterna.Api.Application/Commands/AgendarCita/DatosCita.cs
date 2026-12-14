using ConsultaExterna.Api.Application.Interfaces;

namespace ConsultaExterna.Api.Application.Commands.AgendarCita;

/// <summary>Acceso a datos de los CU-04 a CU-06: la conexión de escritura y los repositorios que comparten su transacción.</summary>
public sealed class DatosCita(
    IConexionesBaseDatos conexiones,
    IEspaciosRepository espacios,
    ICitasRepository citas,
    ISolicitudesCitaRepository solicitudes)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IEspaciosRepository Espacios => espacios;

    public ICitasRepository Citas => citas;

    /// <summary>Solicitudes de cita de otros módulos (REC-003), que el CU-04 liga a su cita.</summary>
    public ISolicitudesCitaRepository Solicitudes => solicitudes;
}
