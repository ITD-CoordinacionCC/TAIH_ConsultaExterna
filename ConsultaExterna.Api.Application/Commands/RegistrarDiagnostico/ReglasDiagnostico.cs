using ConsultaExterna.Api.Application.Commands.AgendarCita;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.RegistrarDiagnostico;

/// <summary>Reglas del CU-10 sobre el código del diagnóstico; las de la consulta están en <see cref="ReglasConsultaAbierta"/>.</summary>
public static class ReglasDiagnostico
{
    /// <summary>
    /// Por qué no se puede registrar el código, o <c>null</c> si existe, no está registrado en la
    /// consulta y, si es principal, la consulta todavía no tiene principal.
    /// </summary>
    public static Rechazo? RechazarCodigo(Cie10ParaDiagnostico? cie10, TipoDiagnostico tipo) =>
        cie10 is null ? new Rechazo(TipoFalla.NoEncontrado, MensajesError.CodigoCie10NoEncontrado)
        : cie10.Registrado ? new Rechazo(TipoFalla.Duplicado, MensajesError.DiagnosticoDuplicado)
        : tipo == TipoDiagnostico.Principal && cie10.ConsultaTienePrincipal
            ? new Rechazo(TipoFalla.Validacion, MensajesError.PrincipalDuplicado)
        : null;
}
