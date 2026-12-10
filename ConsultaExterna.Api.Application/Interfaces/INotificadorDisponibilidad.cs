using ConsultaExterna.Api.Domain.dtos.responses;

namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>Avisa por el socket qué espacios cambiaron. Se llama después de confirmar la transacción.</summary>
public interface INotificadorDisponibilidad
{
    Task NotificarAsync(List<DisponibilidadEspacioResponse> espacios, CancellationToken cancellationToken);
}
