using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Commands.RegistrarDiagnostico;

/// <summary>Acceso a datos del CU-10: la conexión de escritura y los repositorios que comparten su transacción.</summary>
public sealed class DatosDiagnostico(
    IConexionesBaseDatos conexiones,
    IConsultasRepository consultas,
    ICie10Repository cie10,
    IRepository<Diagnostico> diagnosticos)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IConsultasRepository Consultas => consultas;

    public ICie10Repository Cie10 => cie10;

    public IRepository<Diagnostico> Diagnosticos => diagnosticos;
}
