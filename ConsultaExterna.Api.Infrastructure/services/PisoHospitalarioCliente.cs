using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>Cliente de la API de Piso Hospitalario, según el contrato propuesto de ENV-009: recibe la referencia con la clave que genera Consulta Externa.</summary>
public sealed class PisoHospitalarioCliente(HttpClient http, ILogger<PisoHospitalarioCliente> logger) : IPisoHospitalarioCliente
{
    public const string Ruta = "api/externa/v1/solicitudes-hospitalizacion";

    private static readonly DestinoHttp Destino = new("Piso Hospitalario", MensajesError.PisoHospitalarioNoDisponible);

    public ServicioDestino Servicio => ServicioDestino.PisoHospitalario;

    public Task<Resultado<string>> ReferirAsync(ReferenciaEnviada referencia, CancellationToken cancellationToken) =>
        new EnvioReferencia(http, logger, Destino).EnviarAsync(Ruta, EnvioReferencia.Cuerpo(referencia), referencia.Folio, cancellationToken);
}
