using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using Microsoft.AspNetCore.SignalR;

namespace ConsultaExterna.Api.Hubs;

/// <summary>Envía un mensaje por transacción con todos los espacios que cambiaron.</summary>
public sealed class NotificadorDisponibilidad(IHubContext<DisponibilidadHub> hub) : INotificadorDisponibilidad
{
    public Task NotificarAsync(List<DisponibilidadEspacioResponse> espacios, CancellationToken cancellationToken) =>
        hub.Clients.All.SendAsync(MensajesSocket.DisponibilidadAgendaCambiada, espacios, cancellationToken);
}
