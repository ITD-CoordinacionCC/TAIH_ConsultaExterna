using ConsultaExterna.Api.Application.Interfaces;

namespace ConsultaExterna.Api.Application.Commands.SolicitarEstudio;

/// <summary>Acceso a datos del CU-14: la conexión de escritura, los repositorios que comparten su transacción e Imagenología.</summary>
public sealed class DatosEstudio(
    IConexionesBaseDatos conexiones,
    IConsultasRepository consultas,
    ISolicitudesEstudioRepository estudios,
    IImagenologiaCliente imagenologia)
{
    public IConexionesBaseDatos Conexiones => conexiones;

    public IConsultasRepository Consultas => consultas;

    public ISolicitudesEstudioRepository Estudios => estudios;

    public IImagenologiaCliente Imagenologia => imagenologia;
}
