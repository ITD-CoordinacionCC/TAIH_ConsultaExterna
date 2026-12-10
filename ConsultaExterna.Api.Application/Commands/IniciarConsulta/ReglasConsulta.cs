using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.IniciarConsulta;

/// <summary>Reglas del CU-09 sobre la cita cuya consulta se inicia.</summary>
public static class ReglasConsulta
{
    /// <summary>
    /// Por qué no se puede iniciar la consulta, o <c>null</c> si la cita existe, es del médico, no
    /// tiene consulta y está en espera. Que ya tenga consulta se revisa antes que el estado, porque
    /// una cita con consulta ya no está en espera.
    /// </summary>
    public static Rechazo? Rechazar(CitaParaConsulta? cita, Guid claveUsuarioMedico) =>
        cita is null ? new Rechazo(TipoFalla.NoEncontrado, MensajesError.CitaNoEncontrada)
        : cita.ClaveUsuarioMedico != claveUsuarioMedico ? new Rechazo(TipoFalla.Validacion, MensajesError.CitaDeOtroMedico)
        : cita.TieneConsulta ? new Rechazo(TipoFalla.Duplicado, MensajesError.CitaConConsulta)
        : cita.Estado != nameof(EstadoCita.EnEspera) ? new Rechazo(TipoFalla.Validacion, MensajesError.CitaNoEnEspera)
        : null;
}
