using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands;

/// <summary>Reglas comunes de los casos de uso que registran algo en una consulta (CU-10 en adelante).</summary>
public static class ReglasConsultaAbierta
{
    /// <summary>Por qué no se puede registrar en la consulta, o <c>null</c> si existe, es del médico y está abierta.</summary>
    public static Rechazo? Rechazar(ConsultaParaRegistro? consulta, Guid claveUsuarioMedico) =>
        consulta is null ? new Rechazo(TipoFalla.NoEncontrado, MensajesError.ConsultaNoEncontrada)
        : consulta.ClaveUsuarioMedico != claveUsuarioMedico ? new Rechazo(TipoFalla.Validacion, MensajesError.ConsultaDeOtroMedico)
        : consulta.Estado != nameof(EstadoConsulta.Abierta) ? new Rechazo(TipoFalla.Validacion, MensajesError.ConsultaCerrada)
        : null;
}
