using ConsultaExterna.Api.Application.Interfaces;

namespace ConsultaExterna.Api.Application.Commands.ReferirPaciente;

/// <summary>Acceso a datos del CU-18: la conexión de escritura, los repositorios que comparten su transacción y los servicios destino.</summary>
public sealed class DatosReferencia(
    IConexionesBaseDatos conexiones,
    IConsultasRepository consultas,
    IReferenciasRepository referencias,
    IEnumerable<IDestinoReferencia> destinos)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IConsultasRepository Consultas => consultas;

    public IReferenciasRepository Referencias => referencias;

    public IEnumerable<IDestinoReferencia> Destinos => destinos;
}
