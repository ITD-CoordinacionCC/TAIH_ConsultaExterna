using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.ProgramarHorario;

/// <summary>Reglas del CU-01: cada una es una condición de falla con su mensaje.</summary>
public static class ReglasHorario
{
    public static List<string> Validar(ProgramarHorarioCommand comando, DateTime ahoraLocal)
    {
        var bloque = comando.HoraFin - comando.HoraInicio;
        return Errores(
            (comando.Fecha.ToDateTime(comando.HoraInicio) <= ahoraLocal, MensajesError.HorarioPasado),
            (comando.HoraFin <= comando.HoraInicio, MensajesError.HoraFinNoPosterior),
            (comando.HoraFin > comando.HoraInicio && bloque.Ticks % Duracion(comando.DuracionMinutos).Ticks != 0,
                MensajesError.DuracionNoDivide));
    }

    public static List<string> NoEncontrados(MedicoDetalle? medico, Consultorio? consultorio) =>
        Errores(
            (medico is null, MensajesError.MedicoNoEncontrado),
            (consultorio is null, MensajesError.ConsultorioNoEncontrado));

    public static List<string> Traslapados(Traslapes traslapes) =>
        Errores(
            (traslapes.Medico, MensajesError.MedicoConTraslape),
            (traslapes.Consultorio, MensajesError.ConsultorioConTraslape));

    /// <summary>Divide el horario en espacios consecutivos de la duración indicada.</summary>
    public static List<Espacio> GenerarEspacios(HorarioAtencion horario, long horarioId)
    {
        var duracion = Duracion(horario.DuracionMinutos);
        var cantidad = (int)((horario.HoraFin - horario.HoraInicio).Ticks / duracion.Ticks);
        return Enumerable.Range(0, cantidad)
            .Select(indice => new Espacio
            {
                HorarioId = horarioId,
                HoraInicio = horario.HoraInicio.Add(duracion * indice),
                HoraFin = horario.HoraInicio.Add(duracion * (indice + 1)),
            })
            .ToList();
    }

    private static TimeSpan Duracion(int minutos) => TimeSpan.FromMinutes(minutos);

    private static List<string> Errores(params List<(bool Falla, string Mensaje)> reglas) =>
        reglas.Where(regla => regla.Falla).Select(regla => regla.Mensaje).ToList();
}
