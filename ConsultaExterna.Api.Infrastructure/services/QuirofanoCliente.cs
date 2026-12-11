using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>Cliente de la API de Quirófano, según el contrato propuesto de ENV-008: recibe la referencia con la clave que genera Consulta Externa.</summary>
public sealed class QuirofanoCliente(HttpClient http, ILogger<QuirofanoCliente> logger) : IQuirofanoCliente
{
    public const string Ruta = "api/externa/v1/solicitudes-cirugia";

    private static readonly DestinoHttp Destino = new("Quirófano", MensajesError.QuirofanoNoDisponible);

    public ServicioDestino Servicio => ServicioDestino.Quirofano;

    public Task<Resultado<string>> ReferirAsync(ReferenciaEnviada referencia, CancellationToken cancellationToken) =>
        new EnvioReferencia(http, logger, Destino).EnviarAsync(Ruta, EnvioReferencia.Cuerpo(referencia), referencia.Folio, cancellationToken);
}
