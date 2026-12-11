using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Cliente de la API de Urgencias, según el contrato acordado de ENV-010: la referencia viaja en
/// <c>{ "data": { "type": "referencia", "attributes" } }</c> con el folio de Consulta Externa (con el
/// mismo folio, Urgencias responde 200 con el mismo folio suyo), el paciente, el motivo, el
/// diagnóstico como objeto (<c>codigoCie10</c> y <c>descripcion</c>), la prioridad (<c>NORMAL</c> o
/// <c>URGENTE</c>) y el médico con su clave pública, porque aún no tiene <c>personalUuid</c>. La
/// respuesta trae el folio en <c>data.attributes.folioSolicitud</c>, como la de los demás destinos.
/// </summary>
public sealed class UrgenciasCliente(HttpClient http, ILogger<UrgenciasCliente> logger) : IUrgenciasCliente
{
    public const string Ruta = "api/externa/v1/referencias";
    public const string TipoReferencia = "referencia";

    private static readonly DestinoHttp Destino = new("Urgencias", MensajesError.UrgenciasNoDisponible);

    public ServicioDestino Servicio => ServicioDestino.Urgencias;

    public Task<Resultado<string>> ReferirAsync(ReferenciaEnviada referencia, CancellationToken cancellationToken) =>
        new EnvioReferencia(http, logger, Destino)
            .EnviarAsync(Ruta, Cuerpo(referencia), referencia.Folio, cancellationToken);

    /// <summary>Urgencias solo distingue lo urgente: las prioridades ordinaria y preferente son normales.</summary>
    private static SolicitudUrgencias Cuerpo(ReferenciaEnviada referencia) => new(new RecursoUrgencias(TipoReferencia, new CuerpoUrgencias(
        ModuloHospital.Codigo,
        referencia.Folio,
        referencia.Consulta.ClavePaciente,
        referencia.Referencia.Motivo,
        new EnvioReferencia.DiagnosticoEnviado(referencia.Diagnostico.CodigoCie10, referencia.Diagnostico.Descripcion),
        referencia.Referencia.Prioridad == PrioridadReferencia.Urgente ? PrioridadUrgencias.Urgente : PrioridadUrgencias.Normal,
        referencia.Consulta.ClaveMedico)));

    private enum PrioridadUrgencias
    {
        Normal,
        Urgente,
    }

    private sealed record SolicitudUrgencias(RecursoUrgencias Data);

    private sealed record RecursoUrgencias(string Type, CuerpoUrgencias Attributes);

    private sealed record CuerpoUrgencias(
        string ModuloOrigen,
        string FolioReferencia,
        Guid PacienteUuid,
        string Motivo,
        EnvioReferencia.DiagnosticoEnviado Diagnostico,
        PrioridadUrgencias Prioridad,
        Guid PersonalUuid);
}
