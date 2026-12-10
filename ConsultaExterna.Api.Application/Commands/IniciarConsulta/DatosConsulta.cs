using ConsultaExterna.Api.Application.Interfaces;

namespace ConsultaExterna.Api.Application.Commands.IniciarConsulta;

/// <summary>Acceso a datos del CU-09: la conexión de escritura y los repositorios que comparten su transacción.</summary>
public sealed class DatosConsulta(IConexionesBaseDatos conexiones, ICitasRepository citas, IConsultasRepository consultas)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public ICitasRepository Citas => citas;

    public IConsultasRepository Consultas => consultas;
}
