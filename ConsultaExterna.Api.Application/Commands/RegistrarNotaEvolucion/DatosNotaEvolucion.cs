using ConsultaExterna.Api.Application.Interfaces;

namespace ConsultaExterna.Api.Application.Commands.RegistrarNotaEvolucion;

/// <summary>Acceso a datos del CU-11: la conexión de escritura y los repositorios que comparten su transacción.</summary>
public sealed class DatosNotaEvolucion(IConexionesBaseDatos conexiones, IConsultasRepository consultas, INotasEvolucionRepository notas)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IConsultasRepository Consultas => consultas;

    public INotasEvolucionRepository Notas => notas;
}
