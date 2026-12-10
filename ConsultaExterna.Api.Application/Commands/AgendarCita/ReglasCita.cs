using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.AgendarCita;

/// <summary>Reglas del CU-04 sobre el espacio elegido.</summary>
public static class ReglasCita
{
    /// <summary>Por qué no se puede agendar en el espacio, o <c>null</c> si está libre y todavía no pasa.</summary>
    public static Rechazo? Rechazar(EspacioDetalle? espacio, DateTime ahoraLocal) =>
        espacio is null ? new Rechazo(TipoFalla.NoEncontrado, MensajesError.EspacioNoEncontrado)
        : espacio.Fecha.ToDateTime(espacio.HoraInicio) <= ahoraLocal ? new Rechazo(TipoFalla.Validacion, MensajesError.EspacioPasado)
        : espacio.Ocupado ? new Rechazo(TipoFalla.Duplicado, MensajesError.EspacioOcupado)
        : null;
}

public sealed record Rechazo(TipoFalla Falla, string Mensaje);
