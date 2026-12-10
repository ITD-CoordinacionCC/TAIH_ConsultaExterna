using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Commands.RegistrarAccionPreventiva;

/// <summary>Acceso a datos del CU-12: la conexión de escritura y los repositorios que comparten su transacción.</summary>
public sealed class DatosAccionPreventiva(
    IConexionesBaseDatos conexiones,
    IConsultasRepository consultas,
    IRepository<AccionPreventiva> acciones)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IConsultasRepository Consultas => consultas;

    public IRepository<AccionPreventiva> Acciones => acciones;
}
