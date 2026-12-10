using ConsultaExterna.Api.Application.Interfaces;

namespace ConsultaExterna.Api.Application.Commands.CerrarConsulta;

/// <summary>Acceso a datos del CU-19: la conexión de escritura, los repositorios que comparten su transacción y Expediente Clínico.</summary>
public sealed class DatosCierre(
    IConexionesBaseDatos conexiones,
    IConsultasRepository consultas,
    ICitasRepository citas,
    IExpedienteCliente expediente)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IConsultasRepository Consultas => consultas;

    public ICitasRepository Citas => citas;

    public IExpedienteCliente Expediente => expediente;
}
