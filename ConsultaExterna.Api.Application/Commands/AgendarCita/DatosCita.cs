using ConsultaExterna.Api.Application.Interfaces;

namespace ConsultaExterna.Api.Application.Commands.AgendarCita;

/// <summary>Acceso a datos de los CU-04 y CU-05: la conexión de escritura y los repositorios que comparten su transacción.</summary>
public sealed class DatosCita(IConexionesBaseDatos conexiones, IEspaciosRepository espacios, ICitasRepository citas)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IEspaciosRepository Espacios => espacios;

    public ICitasRepository Citas => citas;
}
