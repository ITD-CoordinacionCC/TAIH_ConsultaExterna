using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarConsultorios;

public sealed class ListarConsultoriosHandler(IConexionesBaseDatos conexiones, IRepository<Consultorio> consultorios)
    : IRequestHandler<ListarConsultoriosQuery, Resultado<List<ConsultorioResponse>>>
{
    public async Task<Resultado<List<ConsultorioResponse>>> Handle(
        ListarConsultoriosQuery query,
        CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var lista = await consultorios.ListarAsync(conexion, cancellationToken);
        return Resultado<List<ConsultorioResponse>>.Exito(
            lista.ConvertAll(consultorio => new ConsultorioResponse(consultorio.Clave, consultorio.Nombre)));
    }
}
