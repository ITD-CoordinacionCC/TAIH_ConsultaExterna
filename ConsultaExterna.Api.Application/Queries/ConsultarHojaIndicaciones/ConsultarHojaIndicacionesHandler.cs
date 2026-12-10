using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarHojaIndicaciones;

/// <summary>
/// Lee la consulta de la réplica. Solo una consulta cerrada tiene hoja, porque el plan de manejo se
/// captura al cerrarla. Cualquier médico la puede consultar, como el historial.
/// </summary>
public sealed class ConsultarHojaIndicacionesHandler(IConexionesBaseDatos conexiones, IConsultasRepository consultas)
    : IRequestHandler<ConsultarHojaIndicacionesQuery, Resultado<HojaIndicacionesResponse>>
{
    public async Task<Resultado<HojaIndicacionesResponse>> Handle(ConsultarHojaIndicacionesQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var hoja = await consultas.LeerHojaIndicacionesAsync(conexion, query.ClaveConsulta, cancellationToken);
        if (hoja is null)
        {
            return Resultado<HojaIndicacionesResponse>.Fallo(TipoFalla.NoEncontrado, [MensajesError.ConsultaNoEncontrada]);
        }

        if (hoja.Estado != EstadoConsulta.Cerrada)
        {
            return Resultado<HojaIndicacionesResponse>.Fallo(TipoFalla.Validacion, [MensajesError.ConsultaSinCerrar]);
        }

        return Resultado<HojaIndicacionesResponse>.Exito(new HojaIndicacionesResponse(
            query.ClaveConsulta,
            hoja.NombrePaciente,
            hoja.NombreMedico,
            hoja.Especialidad,
            hoja.InicioEn,
            [.. hoja.Diagnosticos.Select(diagnostico =>
                new DiagnosticoHistorialResponse(diagnostico.CodigoCie10, diagnostico.Descripcion, diagnostico.Tipo))],
            hoja.PlanManejo!,
            hoja.FechaSeguimiento)
        {
            Receta = hoja.AReceta(),
            EstudiosSolicitados = hoja.Estudios.ConvertAll(estudio => new EstudioSolicitadoResponse(
                estudio.Clave, estudio.TipoEstudio, estudio.RegionAnatomica, estudio.Prioridad, estudio.FolioImagenologia)),
        });
    }
}
