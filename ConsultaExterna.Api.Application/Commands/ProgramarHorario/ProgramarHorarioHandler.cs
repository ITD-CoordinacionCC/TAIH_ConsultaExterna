using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.ProgramarHorario;

public sealed class ProgramarHorarioHandler(
    IConexionesBaseDatos conexiones,
    RepositoriosHorario repositorios,
    INotificadorDisponibilidad notificador,
    IRelojHospital reloj) : IRequestHandler<ProgramarHorarioCommand, Resultado<HorarioAtencionResponse>>
{
    public async Task<Resultado<HorarioAtencionResponse>> Handle(
        ProgramarHorarioCommand comando,
        CancellationToken cancellationToken)
    {
        var invalidos = ReglasHorario.Validar(comando, reloj.AhoraLocal());
        if (invalidos.Count > 0)
        {
            return Resultado<HorarioAtencionResponse>.Fallo(TipoFalla.Validacion, invalidos);
        }

        await using var conexion = await conexiones.AbrirEscrituraAsync(cancellationToken);
        await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);

        // Bloquear al médico y al consultorio, siempre en ese orden, evita que dos solicitudes
        // simultáneas guarden horarios traslapados.
        var medico = await repositorios.Medicos.BloquearDetalleAsync(transaccion, comando.ClaveMedico, cancellationToken);
        var consultorio = await repositorios.Consultorios.BloquearPorClaveAsync(
            transaccion, comando.ClaveConsultorio, cancellationToken);
        var noEncontrados = ReglasHorario.NoEncontrados(medico, consultorio);
        if (noEncontrados.Count > 0)
        {
            return Resultado<HorarioAtencionResponse>.Fallo(TipoFalla.NoEncontrado, noEncontrados);
        }

        var horario = new HorarioAtencion
        {
            MedicoId = medico!.Id,
            ConsultorioId = consultorio!.Id,
            Fecha = comando.Fecha,
            HoraInicio = comando.HoraInicio,
            HoraFin = comando.HoraFin,
            DuracionMinutos = comando.DuracionMinutos,
        };
        var traslapados = ReglasHorario.Traslapados(
            await repositorios.Horarios.BuscarTraslapesAsync(transaccion, horario, cancellationToken));
        if (traslapados.Count > 0)
        {
            return Resultado<HorarioAtencionResponse>.Fallo(TipoFalla.Duplicado, traslapados);
        }

        var (claveHorario, espacios) = await GuardarAsync(transaccion, horario, cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        await notificador.NotificarAsync(
            espacios.ConvertAll(espacio => new DisponibilidadEspacioResponse
            {
                ClaveEspacio = espacio.Clave,
                ClaveMedico = medico.Clave,
                ClaveConsultorio = consultorio.Clave,
                Especialidad = medico.Especialidad,
                Fecha = horario.Fecha,
                Hora = espacio.HoraInicio,
                Libre = true,
            }),
            cancellationToken);

        return Resultado<HorarioAtencionResponse>.Exito(new HorarioAtencionResponse
        {
            Clave = claveHorario,
            Medico = new MedicoResponse(medico.Clave, medico.Nombre, medico.Especialidad),
            Consultorio = new ConsultorioResponse(consultorio.Clave, consultorio.Nombre),
            Fecha = horario.Fecha,
            HoraInicio = horario.HoraInicio,
            HoraFin = horario.HoraFin,
            DuracionMinutos = horario.DuracionMinutos,
            EspaciosGenerados = espacios.Count,
        });
    }

    /// <summary>Guarda el horario y sus espacios en la transacción; regresa las claves asignadas.</summary>
    private async Task<(Guid Clave, List<EspacioGuardado> Espacios)> GuardarAsync(
        DbTransaction transaccion,
        HorarioAtencion horario,
        CancellationToken cancellationToken)
    {
        var insertado = await repositorios.Horarios.InsertarAsync(transaccion, horario, cancellationToken);
        var guardados = new List<EspacioGuardado>();
        foreach (var espacio in ReglasHorario.GenerarEspacios(horario, insertado.Id))
        {
            var espacioInsertado = await repositorios.Espacios.InsertarAsync(transaccion, espacio, cancellationToken);
            guardados.Add(new EspacioGuardado(espacioInsertado.Clave, espacio.HoraInicio));
        }

        return (insertado.Clave, guardados);
    }

    private sealed record EspacioGuardado(Guid Clave, TimeOnly HoraInicio);
}
