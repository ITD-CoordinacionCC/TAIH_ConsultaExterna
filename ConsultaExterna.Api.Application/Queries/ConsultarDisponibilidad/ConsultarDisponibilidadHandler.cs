using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarDisponibilidad;

public sealed class ConsultarDisponibilidadHandler(
    IConexionesBaseDatos conexiones,
    IEspaciosRepository espacios,
    IRelojHospital reloj) : IRequestHandler<ConsultarDisponibilidadQuery, Resultado<List<EspacioDisponibleResponse>>>
{
    public async Task<Resultado<List<EspacioDisponibleResponse>>> Handle(
        ConsultarDisponibilidadQuery query,
        CancellationToken cancellationToken)
    {
        // Los espacios cuya hora ya pasó en el reloj del hospital no se ofrecen.
        var filtro = new FiltroDisponibilidad(query.ClaveEspecialidad, query.Fecha, query.ClaveMedico, reloj.AhoraLocal());
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var libres = await espacios.ListarLibresAsync(conexion, filtro, cancellationToken);
        return Resultado<List<EspacioDisponibleResponse>>.Exito(libres.ConvertAll(espacio => new EspacioDisponibleResponse
        {
            Clave = espacio.Clave,
            Fecha = query.Fecha,
            HoraInicio = espacio.HoraInicio,
            HoraFin = espacio.HoraFin,
            Medico = new MedicoResponse(espacio.ClaveMedico, espacio.NombreMedico, espacio.Especialidad),
            Consultorio = new ConsultorioResponse(espacio.ClaveConsultorio, espacio.NombreConsultorio),
        }));
    }
}
