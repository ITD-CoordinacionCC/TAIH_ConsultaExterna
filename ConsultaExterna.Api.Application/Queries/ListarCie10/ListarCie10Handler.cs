using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarCie10;

/// <summary>El script carga el catálogo en orden de código, así que el orden de creación es el de código.</summary>
public sealed class ListarCie10Handler(IConexionesBaseDatos conexiones, IRepository<Cie10> cie10)
    : IRequestHandler<ListarCie10Query, Resultado<List<Cie10Response>>>
{
    public async Task<Resultado<List<Cie10Response>>> Handle(ListarCie10Query query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var catalogo = await cie10.ListarAsync(conexion, cancellationToken);
        return Resultado<List<Cie10Response>>.Exito(catalogo.ConvertAll(codigo => new Cie10Response(codigo.Codigo, codigo.Descripcion)));
    }
}
