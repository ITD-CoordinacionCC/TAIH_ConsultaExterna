using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarMedicos;

public sealed class ListarMedicosHandler(IConexionesBaseDatos conexiones, IMedicosRepository medicos)
    : IRequestHandler<ListarMedicosQuery, Resultado<List<MedicoResponse>>>
{
    public async Task<Resultado<List<MedicoResponse>>> Handle(ListarMedicosQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var lista = await medicos.ListarDetalleAsync(conexion, cancellationToken);
        return Resultado<List<MedicoResponse>>.Exito(
            lista.ConvertAll(medico => new MedicoResponse(medico.Clave, medico.Nombre, medico.Especialidad)));
    }
}
