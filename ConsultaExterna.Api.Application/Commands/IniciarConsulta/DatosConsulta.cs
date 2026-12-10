using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Commands.IniciarConsulta;

/// <summary>Acceso a datos del CU-09: la conexión de escritura y los repositorios que comparten su transacción.</summary>
public sealed class DatosConsulta(IConexionesBaseDatos conexiones, ICitasRepository citas, IRepository<Consulta> consultas)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public ICitasRepository Citas => citas;

    public IRepository<Consulta> Consultas => consultas;
}
