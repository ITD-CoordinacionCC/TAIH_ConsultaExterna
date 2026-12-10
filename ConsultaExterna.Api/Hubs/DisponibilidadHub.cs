using ConsultaExterna.Api.Configuracion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ConsultaExterna.Api.Hubs;

/// <summary>
/// Socket de disponibilidad. Solo emite <c>DisponibilidadAgendaCambiada</c>; los clientes no
/// pueden invocar nada, porque los cambios ocurren por los commands.
/// </summary>
[Authorize(Policy = PoliticasAutorizacion.Interna)]
public sealed class DisponibilidadHub : Hub;
