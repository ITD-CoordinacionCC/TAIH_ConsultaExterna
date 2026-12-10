using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarEspecialidades;

public sealed class ListarEspecialidadesHandler(IConexionesBaseDatos conexiones, IRepository<Especialidad> especialidades)
    : IRequestHandler<ListarEspecialidadesQuery, Resultado<List<EspecialidadResponse>>>
{
    public async Task<Resultado<List<EspecialidadResponse>>> Handle(
        ListarEspecialidadesQuery query,
        CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var lista = await especialidades.ListarAsync(conexion, cancellationToken);
        return Resultado<List<EspecialidadResponse>>.Exito(
            lista.ConvertAll(especialidad => new EspecialidadResponse(especialidad.Clave, especialidad.Nombre)));
    }
}
