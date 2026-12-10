using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Commands.EmitirReceta;

/// <summary>Acceso a datos del CU-17: la conexión de escritura, los repositorios que comparten su transacción y Farmacia.</summary>
public sealed class DatosReceta(
    IConexionesBaseDatos conexiones,
    IConsultasRepository consultas,
    IRecetasRepository recetas,
    IRepository<PartidaReceta> partidas,
    IFarmaciaCliente farmacia)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IConsultasRepository Consultas => consultas;

    public IRecetasRepository Recetas => recetas;

    public IRepository<PartidaReceta> Partidas => partidas;

    public IFarmaciaCliente Farmacia => farmacia;
}
